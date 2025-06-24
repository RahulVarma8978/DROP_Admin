using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CPPA.SharedKernel.Interfaces
{
    public interface IAzureDataLakeService
    {
        Task UploadLogFileAsync(
            string directoryPath,
            string fileName,
            Stream content,
            CancellationToken cancellationToken = default);

        Task AppendToLogFileAsync(
            string filePath,
            string logEntry,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<string>> ListFilesAsync(
            string directoryPath,
            CancellationToken cancellationToken = default);

        Task DeleteLogFileAsync(
            string filePath,
            CancellationToken cancellationToken = default);
    }
}
