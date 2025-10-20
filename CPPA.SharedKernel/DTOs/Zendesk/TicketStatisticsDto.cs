namespace CPPA.SharedKernel.DTOs.Zendesk
{
    public class TicketStatisticsDto
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int PendingTickets { get; set; }
        public int SolvedTickets { get; set; }
        public int ClosedTickets { get; set; }
        public int NewTickets { get; set; }
        public int HighPriorityTickets { get; set; }
        public int UrgentPriorityTickets { get; set; }

        /// <summary>
        /// Calculated property: OpenTickets + PendingTickets + NewTickets
        /// </summary>
        public int ActiveTickets => OpenTickets + PendingTickets + NewTickets;
    }
}