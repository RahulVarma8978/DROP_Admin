namespace CPPA.SharedKernel.DTOs.Zendesk
{
    public class ZendeskTicketDto
    {
        public long id { get; set; }
        public string? url { get; set; }
        public string? external_id { get; set; }
        public string? subject { get; set; }
        public string? description { get; set; }
        public string? priority { get; set; }
        public string? status { get; set; }
        public long? requester_id { get; set; }
        public long? submitter_id { get; set; }
        public long? assignee_id { get; set; }
        public long? organization_id { get; set; }
        public long? group_id { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        public List<string>? tags { get; set; }
        public List<CustomField>? custom_fields { get; set; }
        public string? Subtype { get; set; }
        public string? SourceOfOrigination { get; set; }
        public string? RequesterEmail { get; set; }
        public long? custom_status_id { get; set; }

        public class CustomField
        {
            public long id { get; set; }
            public string? value { get; set; }
        }
    }
}