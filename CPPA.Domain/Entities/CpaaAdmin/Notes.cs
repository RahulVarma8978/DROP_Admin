using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class Notes : EntityBase
    {
        [Key]
        public Guid Id { get; set; }

        public DateTime NotesDate { get; set; }

        public Guid DatabrokerId { get; set; }
        public Guid NotesTypeId { get; set; }

        [Required]
        public string Comments { get; set; }
    }
}
