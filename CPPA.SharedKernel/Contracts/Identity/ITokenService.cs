namespace CPPA.DROP.SharedKernel.Contracts.Identity;

public interface ITokenService
{
    Task<string?> GetValidAccessTokenAsync();
}
