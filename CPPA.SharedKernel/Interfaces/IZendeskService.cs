using CPPA.SharedKernel.DTOs.Zendesk;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IZendeskService
    {
        Task<ApiResult> CreateTicketAsync(ContactFormModel form, CancellationToken ct);
        Task<ApiResult<ZendeskAppealStatus>> GetTicketStatusAsync(string ticketId, CancellationToken ct);
        Task<ApiResult<TicketStatisticsDto>> GetTicketStatisticsAsync(CancellationToken ct);
        Task<ApiResult<int>> GetUnassignedTicketsCountAsync(CancellationToken ct);
        Task<ApiResult<List<ZendeskTicketDto>>> GetUnassignedTicketsAsync(CancellationToken ct);

    }
}
