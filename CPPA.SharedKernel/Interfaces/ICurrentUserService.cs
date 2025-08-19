namespace CPPA.SharedKernel.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; set; }
        string? UserName { get; set;}
        IEnumerable<string> Roles { get; set; }
        string? UserType { get; set; }
        string? Email { get; set; }
    }
}
