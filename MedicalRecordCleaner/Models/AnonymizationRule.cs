namespace MedicalRecordCleaner.Models;

/// <summary>
/// A single PII/PHI anonymization rule loaded from anonymization-rules.json.
/// </summary>
public sealed class AnonymizationRule
{
    /// <summary>Human-readable name, e.g. "PatientName".</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Optional list of Vietnamese/English keyword triggers.</summary>
    public List<string> Keywords { get; set; } = new();

    /// <summary>Regular expression pattern to match PII.</summary>
    public string Pattern { get; set; } = string.Empty;

    /// <summary>Replacement text. Defaults to [ẨN DANH]. Use {{CASE}} to insert a per-patient case ID.</summary>
    public string Replacement { get; set; } = "[ẨN DANH]";

    /// <summary>When true, replaces the matched name with a consistent "Case XXXX" ID per document.</summary>
    public bool UsePatientCase { get; set; } = false;
}
