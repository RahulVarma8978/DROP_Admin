using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class FinancialYear
    {
        public Guid Id { get; set; }
        public int Year { get; set; }
        public DateTime EndDate { get; set; }

        public ICollection<DataBroker> DataBrokers { get; set; }
    }
}
