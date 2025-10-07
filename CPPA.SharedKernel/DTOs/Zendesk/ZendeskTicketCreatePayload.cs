namespace CPPA.SharedKernel.DTOs.Zendesk
{
    public record ZendeskTicketCreatePayload
    {
        public required Ticket ticket { get; set; }
        public record Ticket 
        { 
            public string? subject { get; set; }
            public Comment? comment { get; set; }
            public Requester? requester { get; set; } 
            public List<string>? tags { get; set; }
            public List<CustomField>? custom_fields { get; set; } 
            public long? group_id { get; set; }
            public string? subType { get; set; }
            public string? sourceOfOrigination { get; set; }
        }

        public record Comment 
        { 
            public string? body { get; set; } 
        }

        public record Requester 
        { 
            public string? name { get; set; } 
            public string? email { get; set; } 
        }

        public record CustomField 
        {
            public long id { get; set; }
            public string? value { get; set; } 
        }
        
    }
}
