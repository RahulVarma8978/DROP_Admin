using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface ILogMessageHandler
    {
        /// <summary>
        /// Processes the raw JSON payload of a log message.
        /// </summary>
        Task HandleAsync(string messagePayload, CancellationToken cancellationToken = default);
    }
}
