using Azure.Identity;
using CPPA.SharedKernel.DTOs.DataBrokers;
using Microsoft.Graph;
using Microsoft.Graph.Models;

namespace CPPA.DROP.Admin.UI.Services
{
    public class GraphUserServices
    {
        private readonly GraphServiceClient _graphClient;
        private readonly IConfiguration _configuration;
        public IConfiguration Configuration => _configuration;

        public GraphUserServices(IConfiguration configuration)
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

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            var tenantDomain = _configuration["AzureAd:Domain"];
            var users = await _graphClient.Users
                 .GetAsync(requestConfiguration =>
                 {
                     requestConfiguration.QueryParameters.Filter = $"identities/any(c:c/issuerAssignedId eq '{email}' and c/issuer eq '{tenantDomain}')";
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

        public async Task RemoveDirectoryRoleAsync(string email)
        {
            var roleId = await EnsureDirectoryRoleExistsAsync();

            if (!string.IsNullOrWhiteSpace(roleId))

            {
                if (string.IsNullOrEmpty(email)) throw new ArgumentNullException(nameof(email));
                if (string.IsNullOrEmpty(roleId)) throw new ArgumentNullException(nameof(roleId));

                try
                {
                    var tenantDomain = _configuration["AzureAd:Domain"];

                    var existingUser = await GetUserByEmailAsync(email, tenantDomain);
                    if (existingUser != null)
                    {

                        // Add to Directory Readers role
                        if (!string.IsNullOrWhiteSpace(roleId))
                            await _graphClient.DirectoryRoles[roleId].Members[existingUser.Id].Ref.DeleteAsync();

                    }


                    Console.WriteLine($"User {existingUser.Id} removed from role {roleId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error removing user from directory role: {ex.Message}");
                    throw;
                }

            }
        }

        public async Task<Invitation> InviteExternalUserAsync(string email, string redirectUrl, string firstName, string lastName,string role)
        {
            var invitation = new Invitation
            {
                InvitedUserEmailAddress = email,
                InviteRedirectUrl = redirectUrl,
                SendInvitationMessage = true,
                
                
                // Set display name as "FirstName LastName"
                InvitedUserDisplayName = $"{firstName} {lastName}",
                InvitedUserType = "Guest",
                InvitedUserMessageInfo = new InvitedUserMessageInfo
                {
                    CustomizedMessageBody = $"Hello {lastName}, {firstName}, please accept the invitation to access the application {redirectUrl}."
                }
              
            };

            try
            {
                var result = await _graphClient.Invitations.PostAsync(invitation);

                // Try to get the user object ID from the invitation response
                var userId = result?.InvitedUser?.Id;

                // 3. Get the DropAdmin group ID from configuration
                var groupId = "" ;

                switch (role)
                {
                    case "CPPA-Admin":
                        groupId = _configuration["DropAdminGroupClaim"];
                        break;
                    case "CPPA-User":
                        groupId = _configuration["DropDataBrokerGroupClaim"];
                        break;
                    default:
                        groupId = _configuration["DropEnforcementTeamClaim"];
                        break;
                }

                // 4. Add the user to the DropAdmin group
                if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(groupId))
                {
                    await AddUserToGroupAsync(userId, groupId);
                }

                return result; // <-- Ensure you return the Invitation object here
            }
            catch (ServiceException ex)
            {
                Console.WriteLine($"Error inviting external user: {ex.Message}");
                throw;
            }
        }

        //Added
        public async Task<List<UserGroupInfoDto>> GetAllUsersWithGroupsAsync()
        {
            var result = new List<UserGroupInfoDto>();
            try
            {
                var usersResponse = await _graphClient.Users.GetAsync(config =>
                {
                    config.QueryParameters.Select = new[] { "id", "displayName", "identities", "creationType" };
                });
                if (usersResponse?.Value != null)
                {
                    foreach (var user in usersResponse.Value)
                    {
                        var userInfo = new UserGroupInfoDto
                        {
                            UserId = user.Id,
                            DisplayName = user.DisplayName,
                            CreationType = user.CreationType,
                            Email = user.Identities?.FirstOrDefault(i=> i.SignInType=="emailAddress")?.IssuerAssignedId ?? "N/A"
                        };
                        try
                        {
                            var memberOf = await _graphClient.Users[user.Id].MemberOf.GetAsync();
                            if (memberOf?.Value != null)
                            {
                                foreach (var directoryObject in memberOf.Value)
                                {
                                    if (directoryObject is Group group)
                                    {
                                        userInfo.Groups.Add(new GroupInfoDto
                                        {
                                            GroupId = group.Id,
                                            DisplayName = group.DisplayName
                                        });
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Failed to get groups for user {user.DisplayName}: {ex.Message}");
                        }
                        result.Add(userInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching users with groups: {ex.Message}");
            }
            return result;
        }


    }
}
