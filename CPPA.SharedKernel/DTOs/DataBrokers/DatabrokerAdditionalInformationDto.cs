using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.DTOs.DataBrokers
{
    public class DatabrokerAdditionalInformationDto
    {
        public Guid Id { get; set; }

        public Guid DatabrokerId { get; set; }

        public Guid FinancialYearId { get; set; }
        public string? AdditionalInformation { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Name { get; set; }
        public string? JobTitle { get; set; }
        public DateTime DateSign { get; set; }

        public byte[] RowVersion { get; set; } = null!;
        public virtual FinancialYearDto FinancialYear { get; set; } = null!;
        public virtual DataBrokerDto DataBroker { get; set; } = null!;
    }

    public class DatabrokerAdditionalInformationCreateOrUpdateDto
    {
        public Guid Id { get; set; }

        public Guid DatabrokerId { get; set; }
        public Guid? FinancialYearId { get; set; }
        public string? AdditionalInformation { get; set; }
        public string? PaymentMethod { get; set; }
        public string? Name { get; set; }
        public string? JobTitle { get; set; }
        public DateTime DateSign { get; set; }
      
    }
}
