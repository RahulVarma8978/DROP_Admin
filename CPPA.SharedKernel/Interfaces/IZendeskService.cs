using CPPA.SharedKernel.DTOs.Zendesk;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IZendeskService
    {
        Task<ApiResult> CreateTicketAsync(ContactFormModel form, CancellationToken ct);
        Task<ApiResult<string>> GetTicketStatusAsync(string ticketId, CancellationToken ct);
    }
}
