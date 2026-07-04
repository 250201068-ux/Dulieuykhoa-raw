namespace MedicalRecordCleaner.Interfaces;

/// <summary>
/// Factory that resolves the correct <see cref="IDocumentReader"/> for a given file.
/// </summary>
public interface IDocumentReaderFactory
{
    /// <summary>
    /// Returns the reader appropriate for the supplied file extension.
    /// </summary>
    /// <param name="filePath">Path whose extension determines the reader.</param>
    IDocumentReader GetReader(string filePath);

    /// <summary>
    /// Returns true when the factory supports the given file extension.
    /// </summary>
    bool IsSupported(string filePath);
}
