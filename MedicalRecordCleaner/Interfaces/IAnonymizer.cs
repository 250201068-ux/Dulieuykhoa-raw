namespace MedicalRecordCleaner.Interfaces;

/// <summary>
/// Detects and removes personally identifiable information from text
/// while preserving all clinical content.
/// </summary>
public interface IAnonymizer
{
    /// <summary>
    /// Returns a copy of <paramref name="text"/> with all PII/PHI replaced.
    /// </summary>
    /// <param name="text">Raw extracted document text.</param>
    /// <returns>Anonymized text.</returns>
    string Anonymize(string text);
}
