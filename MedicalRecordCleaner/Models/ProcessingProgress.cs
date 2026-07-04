namespace MedicalRecordCleaner;

/// <summary>
/// Progress snapshot reported after each file is processed.
/// </summary>
public sealed class ProcessingProgress
{
    /// <summary>Name (not full path) of the file just processed.</summary>
    public string CurrentFile { get; init; } = string.Empty;

    /// <summary>Number of files processed so far (success + failure).</summary>
    public int Processed { get; init; }

    /// <summary>Total number of files to process.</summary>
    public int Total { get; init; }

    /// <summary>Number of files that failed.</summary>
    public int Failed { get; init; }

    /// <summary>True when the most recently processed file failed.</summary>
    public bool LastFailed { get; init; }
}
