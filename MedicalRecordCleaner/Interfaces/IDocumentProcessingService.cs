using MedicalRecordCleaner;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalRecordCleaner.Interfaces;

/// <summary>
/// Orchestrates the full read → anonymize → export pipeline.
/// </summary>
public interface IDocumentProcessingService
{
    /// <summary>
    /// Processes all supported documents found (recursively) inside
    /// <paramref name="inputFolder"/> and writes cleaned files to
    /// <paramref name="outputFolder"/>.
    /// </summary>
    /// <param name="inputFolder">Root folder to scan.</param>
    /// <param name="outputFolder">Destination for cleaned files.</param>
    /// <param name="progress">Optional progress reporter.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task ProcessAsync(
        string inputFolder,
        string outputFolder,
        IProgress<ProcessingProgress>? progress,
        CancellationToken cancellationToken);
}
