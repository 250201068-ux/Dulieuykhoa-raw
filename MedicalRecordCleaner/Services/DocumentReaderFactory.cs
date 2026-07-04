using MedicalRecordCleaner.Interfaces;
using MedicalRecordCleaner.Readers;

namespace MedicalRecordCleaner.Services;

/// <summary>
/// Resolves the correct <see cref="IDocumentReader"/> by file extension.
/// </summary>
public sealed class DocumentReaderFactory : IDocumentReaderFactory
{
    private readonly Dictionary<string, IDocumentReader> _readers;

    public DocumentReaderFactory(
        PdfDocumentReader pdfReader,
        DocxDocumentReader docxReader,
        DocDocumentReader docReader)
    {
        _readers = new Dictionary<string, IDocumentReader>(StringComparer.OrdinalIgnoreCase)
        {
            [".pdf"]  = pdfReader,
            [".docx"] = docxReader,
            [".doc"]  = docReader,
        };
    }

    /// <inheritdoc/>
    public IDocumentReader GetReader(string filePath)
    {
        var ext = Path.GetExtension(filePath);
        if (_readers.TryGetValue(ext, out var reader))
            return reader;

        throw new NotSupportedException($"No reader available for extension '{ext}'.");
    }

    /// <inheritdoc/>
    public bool IsSupported(string filePath)
    {
        var ext = Path.GetExtension(filePath);
        return _readers.ContainsKey(ext);
    }
}
