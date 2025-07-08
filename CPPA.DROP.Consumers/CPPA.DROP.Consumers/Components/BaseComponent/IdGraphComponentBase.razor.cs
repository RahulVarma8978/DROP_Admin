using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using CPPA.DROP.Consumers.Services;
using CPPA.DROP.Consumers.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using CPPA.DROP.Consumers.Components.Validators;
using CPPA.SharedKernel.DTOs.Consumers;



namespace CPPA.DROP.Consumers.Components.BaseComponent
{
    public partial class IDGraphComponentBase : ComponentBase
    {
        public const int MAX_NAME_FIELDS = 3;
        public const int MAX_DATE_FIELDS = 2;
        public const int MAX_ZIP_FIELDS = 3;
        public const int MAX_EMAIL_FIELDS = 5;
        public const int MAX_PHONE_FIELDS = 3;
        public const int MAX_DEVICE_FIELDS = 3;

        public IDGraphForm idGraph = new IDGraphForm();
        protected EditContext? editContext;

        protected NameValidator nameValidator = new NameValidator();
        protected DateOfBirthValidator dateValidator = new DateOfBirthValidator();
        protected ZipCodeValidator zipValidator = new ZipCodeValidator();
        protected EmailAddressValidator emailValidator = new EmailAddressValidator();
        protected PhoneNumberValidator numberValidator = new PhoneNumberValidator();

        public string? errorMessage = string.Empty;

        private IEnumerable<Claim> claims = Enumerable.Empty<Claim>();
        [CascadingParameter]
        public Task<AuthenticationState>? AuthState { get; set; }

        [Inject]
        public required ConsumerApiClient ConsumerApiClient { get; set; }

        [Inject]
        public required SharedRequestService SharedRequestService { get; set; }

        /// <summary>
        /// Initializes the component and sets up the authentication state and edit context.
        /// </summary>
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            if (AuthState == null)
                return;

            var authState = await AuthState;
            claims = authState.User.Claims;

            string? guidStr = claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            guidStr = new string(guidStr?.Where(x => char.IsWhiteSpace(x) || char.IsLetterOrDigit(x)).ToArray());

            Guid guid = Guid.Parse(guidStr);

            idGraph.ConsumerGuid = guid;

            editContext = new EditContext(idGraph);
        }

        /// <summary>
        /// Checks for duplicate email addresses in the ID graph.
        /// </summary>
        public void CheckForDuplicateEmails()
        {
            MarkDuplicateEmails();

            for (int i = 0; i < idGraph.EmailAddresses.Count; i++)
            {
                if (!string.IsNullOrEmpty(idGraph.EmailAddresses[i].Value))
                {
                    FieldIdentifier fieldIdentifier = FieldIdentifier.Create(() => idGraph.EmailAddresses[i].Value);
                    editContext?.NotifyFieldChanged(fieldIdentifier);
                }
            }
        }

        /// <summary>
        /// Checks for duplicate phone numbers in the ID graph.
        /// </summary>
        public void CheckForDuplicatePhoneNumbers()
        {
            MarkDuplicatePhoneNumbers();
            for (int i = 0; i < idGraph.PhoneNumbers.Count; i++)
            {
                if (!string.IsNullOrEmpty(idGraph.PhoneNumbers[i].Value))
                {
                    FieldIdentifier fieldIdentifier = FieldIdentifier.Create(() => idGraph.PhoneNumbers[i].Value);
                    editContext?.NotifyFieldChanged(fieldIdentifier);
                }
            }
        }

        /// <summary>
        /// Marks duplicate email addresses in the ID graph.
        /// </summary>
        public void MarkDuplicateEmails()
        {
            for (int i = 0; i < idGraph.EmailAddresses.Count; i++)
            {
                idGraph.EmailAddresses[i].isDuplicate = idGraph.EmailAddresses.Count(x => x.Value == idGraph.EmailAddresses[i].Value) > 1;
            }
        }

        /// <summary>
        /// Marks duplicate phone numbers in the ID graph.
        /// </summary>
        public void MarkDuplicatePhoneNumbers()
        {
            for (int i = 0; i < idGraph.PhoneNumbers.Count; i++)
            {
                idGraph.PhoneNumbers[i].isDuplicate = idGraph.PhoneNumbers.Count(x => x.Value == idGraph.PhoneNumbers[i].Value) > 1;
            }
        }

        /// <summary>
        /// Clones the ID graph, removing null or empty values.
        /// </summary>
        public IDGraphForm CloneIdGraphWithoutNullOrEmptyValues()
        {
            IDGraphForm clonedForm = new IDGraphForm
            {
                ConsumerGuid = idGraph.ConsumerGuid,
                Names = idGraph.Names.Where(name => !string.IsNullOrEmpty(name.FirstName) && !string.IsNullOrEmpty(name.LastName)).ToList(),
                DateOfBirths = idGraph.DateOfBirths.Where(dob => !string.IsNullOrEmpty(dob.Value)).ToList(),
                ZipCodes = idGraph.ZipCodes.Where(zip => !string.IsNullOrEmpty(zip.Value)).ToList(),
                EmailAddresses = idGraph.EmailAddresses.Where(email => !string.IsNullOrEmpty(email.Value)).ToList(),
                PhoneNumbers = idGraph.PhoneNumbers.Where(phone => !string.IsNullOrEmpty(phone.Value)).ToList(),
                DeviceIdentifiers = idGraph.DeviceIdentifiers.Where(device => !string.IsNullOrEmpty(device.Value)).ToList(),
                AuthorizedAgent = idGraph.AuthorizedAgent
            };
            return clonedForm;
        }
        public async Task ProcessPendingSelections(Guid requestId)
        {
            try
            {
                var toInsertList = new List<DropRequestExcludedEntry>();

                // Add unselected brokers to the excluded list
                foreach (var selection in SharedRequestService.PendingSelections.Where(s => !s.IsSelected))
                {
                    toInsertList.Add(new DropRequestExcludedEntry
                    {
                        RequestId = requestId,
                        DataBrokerId = selection.DatabrokerId
                    });
                }

                if (toInsertList.Any())
                {
                    var updateData = new UpdateExcludedBrokersRequestDto
                    {
                        ToInsert = toInsertList,
                        ToDelete = new List<DropRequestExcludedEntry>() // No deletes on initial submission
                    };

                    await ConsumerApiClient.UpdateExcludedBrokersAsync(updateData);
                }

                // Clear pending selections after processing
                SharedRequestService.ClearPendingSelections();
            }
            catch (Exception ex)
            {
                errorMessage = $"Error processing data broker selections: {ex.Message}";
            }
        }
    }
}