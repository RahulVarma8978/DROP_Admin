using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Base;

namespace CPPA.Domain.Entities.CpaaAdmin
{
    public class LookUpType : EntityBase
    {
        public Guid Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        public bool IsActive { get; set; }



        // Navigation property
        public ICollection<LookUpCode> LookUpCodes { get; set; }
        public virtual ICollection<DataBroker> DataBrokers { get; set; } = new List<DataBroker>();
    }
}
