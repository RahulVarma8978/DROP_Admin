using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using CPPA.Domain.Entities.Consumer;
using CPPA.Domain.Entities.CpaaAdmin;
using CPPA.SharedKernel.Interfaces;

namespace CPPA.Persistence.IncludeProviders
{
    public class DataBrokerUserIncludeProvider : IIncludeProvider<DataBrokerUser>
    {
        public IEnumerable<Expression<Func<DataBrokerUser, object>>> GetIncludes()
        {
            return new Expression<Func<DataBrokerUser, object>>[]
            {
                d => d.Databroker
            };
        }
    }
}
