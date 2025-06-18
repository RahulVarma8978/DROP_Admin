using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.DROP.Admin.Azure.Functions.Models
{
    public class DataBroker
    {
        public Guid Id { get; set; }
        public string OrganizationName { get; set; }
        public string PointOfContactEmailAddress { get; set; }

        public Guid FinancialYearId { get; set; }
        public FinancialYear FinancialYear { get; set; }
    }

}
