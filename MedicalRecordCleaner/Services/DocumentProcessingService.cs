using Microsoft.Extensions.Logging;
using MedicalRecordCleaner.Interfaces;
using MedicalRecordCleaner.Models;

namespace MedicalRecordCleaner.Services;

/// <summary>
/// Orchestrates the read → anonymize → export pipeline for all documents.
/// </summary>
public sealed class DocumentProcessingService : IDocumentProcessingService
{
    private static readonly string[] SupportedExtensions = { ".pdf", ".docx", ".doc" };

    private readonly IDocumentReaderFactory _readerFactory;
    private readonly IAnonymizer _anonymizer;
    private readonly IFileExporter _exporter;
    private readonly ILogger<DocumentProcessingService> _logger;

    public DocumentProcessingService(
        IDocumentReaderFactory readerFactory,
        IAnonymizer anonymizer,
        IFileExporter exporter,
        ILogger<DocumentProcessingService> logger)
    {
        _readerFactory = readerFactory;
        _anonymizer    = anonymizer;
        _exporter      = exporter;
        _logger        = logger;
    }

    /// <inheritdoc/>
    public async Task ProcessAsync(
        string inputFolder,
        string outputFolder,
        IProgress<ProcessingProgress>? progress,
        CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(outputFolder);

        var files = Directory
            .EnumerateFiles(inputFolder, "*.*", SearchOption.AllDirectories)
            .Where(f => SupportedExtensions.Contains(
                Path.GetExtension(f), StringComparer.OrdinalIgnoreCase))
            .ToList();

        int total     = files.Count;
        int processed = 0;
        int failed    = 0;
        int sequence  = 1;

        var errorLogPath = Path.Combine(outputFolder, "error.log");

        foreach (var filePath in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            DocumentProcessingResult result = await ProcessSingleFileAsync(
                filePath, outputFolder, sequence, cancellationToken);

            processed++;
            if (!result.Success)
            {
                failed++;
                await LogErrorAsync(errorLogPath, filePath, result.ErrorMessage);
            }
            else
            {
                sequence++;
            }

            progress?.Report(new ProcessingProgress
            {
                CurrentFile = Path.GetFileName(filePath),
                Processed   = processed,
                Total       = total,
                Failed      = failed,
                LastFailed  = !result.Success,
            });
        }
    }

    private async Task<DocumentProcessingResult> ProcessSingleFileAsync(
        string filePath,
        string outputFolder,
        int sequence,
        CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var reader = _readerFactory.GetReader(filePath);
            var text   = await Task.Run(() => reader.ExtractText(filePath), cancellationToken);
            var clean  = await Task.Run(() => _anonymizer.Anonymize(text), cancellationToken);
            var outPath = await Task.Run(() => _exporter.Export(clean, outputFolder, sequence), cancellationToken);

            _logger.LogInformation("Processed: {File} → {Out}", filePath, outPath);

            return new DocumentProcessingResult
            {
                SourcePath = filePath,
                OutputPath = outPath,
                Success    = true,
            };
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process {File}", filePath);

            return new DocumentProcessingResult
            {
                SourcePath   = filePath,
                Success      = false,
                ErrorMessage = ex.Message,
            };
        }
    }

    private static async Task LogErrorAsync(string logPath, string filePath, string? message)
    {
        var line = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR | {filePath} | {message}{Environment.NewLine}";
        await File.AppendAllTextAsync(logPath, line, System.Text.Encoding.UTF8);
    }
}
