using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.Infrastructure.AzureDataLakeStorage
{
    public class AzureBlobStorageOptions
    {
        public string ConnectionString { get; set; } = String.Empty;
        public string ContainerName { get; set; } = String.Empty;
        public string Directory {  get; set; } = String.Empty;
    }
}
