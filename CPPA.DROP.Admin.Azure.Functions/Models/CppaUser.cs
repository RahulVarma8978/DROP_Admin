namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class CppaUser
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; }
        public string RoleName { get; set; } = null!;
        public Guid StatusCodeId { get; set; }
        public string Url { get; set; } = null!;
        public string Email { get; set; } = null!;
        public LookUpCode StatusCode { get; set; } = null!;
    }

    public class CppaUserStatusIds
    {
        public static readonly Guid Active = new Guid("0d892679-8be0-4284-ae0e-a1c3db945694");
    }

}
