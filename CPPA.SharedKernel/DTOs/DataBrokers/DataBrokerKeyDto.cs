//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CPPA.SharedKernel.DTOs.DataBrokers
//{
//    public class DataBrokerKeyDto
//    {
//        public Guid Id { get; set; }
//        public Guid DataBrokerId { get; set; }
//        public string? BrokerKey { get; set; }
//        public DateTime StartDate { get; set; }
//        public DateTime EndDate { get; set; }
//        public Guid StatusCodeId { get; set; }

//        [Required, MaxLength(200)]
//        public string CreatedBy { get; set; } = null!;
//        public DateTime CreatedAt { get; set; }
//        [MaxLength(200)]
//        public string? UpdatedBy { get; set; }
//        public DateTime? UpdatedAt { get; set; }
//        public byte[] RowVersion { get; set; } = null!;
//    }
//}
