using Azure.Identity;
using Microsoft.Graph.Models;
using Microsoft.Graph;

namespace CPPA.DROP.DataBroker.UI.Identity
{
    public class GraphUserService
    {
        private readonly GraphServiceClient _graphClient;
        private readonly IConfiguration _configuration;

        public GraphUserService(IConfiguration configuration)
        {
            _configuration = configuration;

            // Initialize the GraphServiceClient using ClientSecretCredential
            var tenantId = _configuration["AzureAd:TenantId"];
            var clientId = _configuration["AzureAd:ClientId"];
            var clientSecret = _configuration["AzureAd:ClientSecret"];

            if (string.IsNullOrWhiteSpace(tenantId) || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
            {
                throw new InvalidOperationException("Azure AD configuration is missing or incomplete.");
            }

            var credential = new ClientSecretCredential(tenantId, clientId, clientSecret);
            _graphClient = new GraphServiceClient(credential, new[] { "https://graph.microsoft.com/.default" });
        }

        public async Task<string> CreateUserAsync(string email, string displayName, string password)
        {
            var tenantDomain = _configuration["AzureAd:Domain"];
            var groupId = _configuration["AzureAd:DropDataBrokerGroupClaim"];

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException(nameof(email), "Email cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(tenantDomain))
                throw new ArgumentNullException(nameof(tenantDomain), "Domain cannot be null or empty.");

            var mailNickname = email.Contains('@') ? email.Split('@')[0] : throw new ArgumentException("Invalid email format", nameof(email));

            // Check if the user already exists
            var existingUser = await GetUserByEmailAsync(email, tenantDomain);
            if (existingUser != null)
            {
                Console.WriteLine("User already exists.");
                return existingUser.Id;
            }
            var user = new User
            {
                AccountEnabled = true,
                DisplayName = displayName,
                MailNickname = mailNickname,
                UserPrincipalName = $"{mailNickname}@{tenantDomain}",
                PasswordProfile = new PasswordProfile
                {
                    Password = password,
                    ForceChangePasswordNextSignIn = false
                },
                Identities = new List<ObjectIdentity>
            {
                new ObjectIdentity
                {
                    SignInType = "emailAddress",
                    Issuer = tenantDomain,
                    IssuerAssignedId = email
                }
            }
            };

            try
            {
                var createdUser = await _graphClient.Users.PostAsync(user);

                if (createdUser != null)
                {

                    // Add to group
                    if (!string.IsNullOrWhiteSpace(groupId))
                        await AddUserToGroupAsync(createdUser?.Id, groupId);

                    var roleId = await EnsureDirectoryRoleExistsAsync();
                    // Add to Directory Readers role
                    if (!string.IsNullOrWhiteSpace(roleId))
                        await AssignDirectoryRoleAsync(createdUser.Id, roleId);
                }
                else
                    throw new InvalidOperationException("Failed to create user.");

                return createdUser.Id;
            }
            catch (ServiceException ex)
            {
                Console.WriteLine($"Error creating user: {ex.Message}");
                throw;
            }
        }

        public async Task AddUserToGroupAsync(string userId, string groupId)
        {
            if (string.IsNullOrEmpty(userId))
                throw new ArgumentNullException(nameof(userId));
            if (string.IsNullOrEmpty(groupId))
                throw new ArgumentNullException(nameof(groupId));

            var reference = new ReferenceCreate
            {
                OdataId = $"https://graph.microsoft.com/v1.0/directoryObjects/{userId}"
            };

            await _graphClient.Groups[groupId].Members.Ref.PostAsync(reference);
        }

        public async Task AssignDirectoryRoleAsync(string userId, string roleId)
        {
            if (string.IsNullOrEmpty(userId)) throw new ArgumentNullException(nameof(userId));
            if (string.IsNullOrEmpty(roleId)) throw new ArgumentNullException(nameof(roleId));

            var directoryRoleReference = new ReferenceCreate
            {
                OdataId = $"https://graph.microsoft.com/v1.0/directoryObjects/{userId}"
            };

            try
            {
                await _graphClient.DirectoryRoles[roleId].Members.Ref.PostAsync(directoryRoleReference);
                Console.WriteLine($"User {userId} assigned to role {roleId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning user to directory role: {ex.Message}");
                throw;
            }
        }

        private async Task<User?> GetUserByEmailAsync(string email, string domain)
        {
            var users = await _graphClient.Users
                 .GetAsync(requestConfiguration =>
                 {
                     requestConfiguration.QueryParameters.Filter = $"identities/any(c:c/issuerAssignedId eq '{email}' and c/issuer eq '{domain}')";
                 });

            var user = users?.Value?.FirstOrDefault();
            return user;
        }

        public async Task<string> EnsureDirectoryRoleExistsAsync()
        {
            var roles = await _graphClient.DirectoryRoles.GetAsync();

            var existingRole = roles.Value?.FirstOrDefault(r => r.DisplayName == "Directory Readers");
            if (existingRole != null)
                return existingRole.Id;

            throw new InvalidOperationException("Directory Readers role does not exist.");
        }

        public async Task<string> AssignDirectoryReaderRoleAsync(string email)
        {
            var tenantDomain = _configuration["AzureAd:Domain"];
            var groupId = _configuration["AzureAd:DropDataBrokerGroupClaim"];

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException(nameof(email), "Email cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(tenantDomain))
                throw new ArgumentNullException(nameof(tenantDomain), "Domain cannot be null or empty.");

            var mailNickname = email.Contains('@') ? email.Split('@')[0] : throw new ArgumentException("Invalid email format", nameof(email));

            // Check if the user already exists
            var existingUser = await GetUserByEmailAsync(email, tenantDomain);
            if (existingUser != null)
            {

                var roleId = await EnsureDirectoryRoleExistsAsync();
                // Add to Directory Readers role
                if (!string.IsNullOrWhiteSpace(roleId))
                    await AssignDirectoryRoleAsync(existingUser.Id, roleId);
            }
            return existingUser.Id;
        }

        public async Task<Invitation> InviteExternalUserAsync(string email, string displayName, string redirectUrl)
        {
            var invitation = new Invitation
            {
                InvitedUserEmailAddress = email,
                InviteRedirectUrl = redirectUrl,
                SendInvitationMessage = true,
                InvitedUserDisplayName = displayName,
                InvitedUserMessageInfo = new InvitedUserMessageInfo
                {
                    CustomizedMessageBody = $"Hello {displayName}, please join our organization to access the application {redirectUrl}."
                }
            };

            try
            {
                return await _graphClient.Invitations.PostAsync(invitation);
            }
            catch (ServiceException ex)
            {
                Console.WriteLine($"Error inviting external user: {ex.Message}");
                throw;
            }
        }
    }
}
