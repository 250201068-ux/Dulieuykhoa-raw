namespace MedicalRecordCleaner.Interfaces;

/// <summary>
/// Reads a document file and extracts its text content.
/// </summary>
public interface IDocumentReader
{
    /// <summary>
    /// Extracts all text from the specified file.
    /// </summary>
    /// <param name="filePath">Absolute path to the document.</param>
    /// <returns>Plain text content of the document.</returns>
    string ExtractText(string filePath);
}
