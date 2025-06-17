//using System;
//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace CPPA.SharedKernel.DTOs.DataBrokers
//{
//    public class LookUpCodeDto
//    {
//        public Guid Id { get; set; }
//        public Guid StatusTypeId { get; set; }
//        [Required, MaxLength(100)]
//        public string Name { get; set; } = null!;
//        [MaxLength(255)]
//        public string? Description { get; set; }
//        public byte[] RowVersion { get; set; } = null!;
//        public int Order { get; set; }
//        public bool IsActive { get; set; }
//    }
//}
