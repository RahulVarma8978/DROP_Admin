using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IIncludeProvider<T>
    {
        IEnumerable<Expression<Func<T, object>>> GetIncludes();
    }
}
