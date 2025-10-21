using System.Linq.Expressions;
using CPPA.Domain.Entities.Consumer;
using CPPA.SharedKernel.Interfaces;

public class ConsumerIncludeProvider : IIncludeProvider<Consumer>
{
    public IEnumerable<Expression<Func<Consumer, object>>> GetIncludes()
    {
        return new Expression<Func<Consumer, object>>[]
        {
            c => c.Names,
            c => c.Emails,
            c => c.Phones,
            c => c.Devices,
            c => c.ZipCodes,
            c=> c.Agents,
            c => c.MAIDs,
            c => c.TVIDs,
            c => c.VINs,
            c => c.DropRequests
        };
    }
}
