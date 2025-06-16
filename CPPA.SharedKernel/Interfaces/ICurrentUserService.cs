namespace CPPA.SharedKernel.Interfaces
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
        string? UserName { get; }
        IEnumerable<string> Roles { get; }
        string? UserType { get; }
        string? Email { get; }
    }
}
