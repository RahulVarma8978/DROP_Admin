using System.Security.Claims;

namespace CPPA.DROP.Consumers.Client
{
    public sealed class UserInfo
    {
        public required string UserId { get; init; }
        public required string FirstName { get; init; }
        public required string LastName { get; init; }
        public required string Birthdate { get; init; }
        public required string Email { get; init; }
        public required string Phone { get; init; }
        public required string Address { get; init; }

        public const string UserIdClaimType = "sub";
        public const string FirstNameClaimType = "given_name";
        public const string LastNameClaimType = "family_name";
        public const string BirthdateClaimType = "birthdate";
        public const string EmailClaimType = "email";
        public const string PhoneClaimType = "phone_number";
        public const string AddressClaimType = "address";

        public static UserInfo FromClaimsPrincipal(ClaimsPrincipal principal) =>
            new()
            {
                UserId = GetRequiredClaim(principal, UserIdClaimType),
                FirstName = GetClaim(principal, FirstNameClaimType),
                LastName = GetClaim(principal, LastNameClaimType),
                Birthdate = GetClaim(principal, BirthdateClaimType),
                Email = GetClaim(principal, EmailClaimType),
                Phone = GetClaim(principal, PhoneClaimType),
                Address = GetClaim(principal, AddressClaimType),
            };

        public ClaimsPrincipal ToClaimsPrincipal() =>
            new(new ClaimsIdentity(
                [new(UserIdClaimType, UserId), new(FirstNameClaimType, FirstName)],
                authenticationType: nameof(UserInfo),
                nameType: FirstNameClaimType,
                roleType: null));

        private static string GetRequiredClaim(ClaimsPrincipal principal, string claimType) =>
            principal.FindFirst(claimType)?.Value ?? throw new InvalidOperationException($"Could not find required '{claimType}' claim.");

        private static string GetClaim(ClaimsPrincipal principal, string claimType) =>
            principal.FindFirst(claimType)?.Value ?? "";
    }
}