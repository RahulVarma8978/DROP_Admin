using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.Consumers
{
    public class ComplaintDto
    {
        public Guid Id { get; set; }

        public Guid? ConsumerGuId { get; set; }

        public Guid? DatabrokerId { get; set; }

        public Guid? CPPAStaffId { get; set; }

        public string? ContactFirstName { get; set; }

        public string? ContactLastName { get; set; }

        public string? ContactMiddleName { get; set; }

        public string? ContactSuffix { get; set; }

        public string? ContactPhoneNumber { get; set; }

        public string? ContactEmail { get; set; }

        public Guid? ContactReason { get; set; }

        public string? AdditonalInformation { get; set; }

        public Guid StatusId { get; set; }
    }
}
