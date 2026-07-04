namespace MedicalRecordCleaner.Interfaces;

/// <summary>
/// Writes anonymized text to an output file.
/// </summary>
public interface IFileExporter
{
    /// <summary>
    /// Exports <paramref name="content"/> to the output folder using a
    /// sequentially numbered filename.
    /// </summary>
    /// <param name="content">Anonymized document text.</param>
    /// <param name="outputFolder">Destination directory.</param>
    /// <param name="sequenceNumber">1-based counter used in the filename.</param>
    /// <returns>Full path of the file that was written.</returns>
    string Export(string content, string outputFolder, int sequenceNumber);
}
