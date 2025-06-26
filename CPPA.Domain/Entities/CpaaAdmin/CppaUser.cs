using CPPA.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class CppaUser : EntityBase
    {
        [Key]
        [Column("Id")]
        public Guid Id { get; set; }
        [StringLength(100)]
        public string FirstName { get; set; } = null!;
        [StringLength(100)]
        public string LastName { get; set; }
        [StringLength(100)]
        public string RoleName { get; set; } = null!;
        public Guid StatusCodeId { get; set; }
        [StringLength(100)]
        public string Url { get; set; } = null!;

        public string Email { get; set; } = null!;

        [ForeignKey("StatusCodeId")]
        public virtual LookUpCode StatusCode { get; set; } = null!;

    }
}
