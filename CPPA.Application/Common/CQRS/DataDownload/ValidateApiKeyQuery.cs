using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace CPPA.Application.Common.CQRS.DataDownload
{
    public class ValidateApiKeyQuery : IRequest<Guid?> // returns Databroker id or null if invalid
    {
        public string ApiKey { get; set; }

        public ValidateApiKeyQuery(string apiKey)
        {
            ApiKey = apiKey;
        }
    }
}
