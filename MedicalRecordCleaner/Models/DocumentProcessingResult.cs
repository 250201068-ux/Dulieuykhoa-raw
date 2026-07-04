namespace MedicalRecordCleaner.Models;

/// <summary>Result for a single document after the full pipeline.</summary>
public sealed class DocumentProcessingResult
{
    /// <summary>Original file path.</summary>
    public string SourcePath { get; init; } = string.Empty;

    /// <summary>Path of the exported output file, if successful.</summary>
    public string? OutputPath { get; init; }

    /// <summary>True when the document was processed without error.</summary>
    public bool Success { get; init; }

    /// <summary>Exception message when <see cref="Success"/> is false.</summary>
    public string? ErrorMessage { get; init; }
}
