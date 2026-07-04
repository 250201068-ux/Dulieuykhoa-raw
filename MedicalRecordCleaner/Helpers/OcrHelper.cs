using Microsoft.Extensions.Logging;

namespace MedicalRecordCleaner.Helpers;

/// <summary>
/// Manages the Tesseract OCR engine and embedded Vietnamese traineddata.
/// </summary>
public sealed class OcrHelper : IDisposable
{
    private readonly ILogger<OcrHelper> _logger;
    private string? _tessdataPath;
    private bool _disposed;

    public OcrHelper(ILogger<OcrHelper> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Extracts the embedded <c>vie.traineddata</c> to a temp directory
    /// and returns the directory path for use by Tesseract.
    /// </summary>
    public string GetTessdataPath()
    {
        if (_tessdataPath is not null)
            return _tessdataPath;

        // Placeholder — implemented in Milestone 3
        _tessdataPath = Path.GetTempPath();
        return _tessdataPath;
    }

    /// <summary>
    /// Performs OCR on an image file and returns the recognised text.
    /// </summary>
    /// <param name="imagePath">Path to the image.</param>
    public string RecognizeText(string imagePath)
    {
        // Placeholder — implemented in Milestone 3
        _logger.LogDebug("OCR requested for {File}", imagePath);
        return string.Empty;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        // Cleanup temp files if extracted
    }
}
