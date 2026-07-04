using MedicalRecordCleaner.Interfaces;

namespace MedicalRecordCleaner.Exporters;

/// <summary>
/// Writes anonymized text to a sequentially numbered UTF-8 text file,
/// preserving the document's paragraph and line-break structure.
/// </summary>
public sealed class TextFileExporter : IFileExporter
{
    private static readonly System.Text.Encoding Utf8NoBom =
        new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    /// <inheritdoc/>
    public string Export(string content, string outputFolder, int sequenceNumber)
    {
        Directory.CreateDirectory(outputFolder);

        var fileName = $"Case_{sequenceNumber:D6}.txt";
        var fullPath = Path.Combine(outputFolder, fileName);

        // Normalise line endings to Environment.NewLine and trim trailing whitespace per line
        var normalised = NormaliseLineEndings(content);

        File.WriteAllText(fullPath, normalised, Utf8NoBom);
        return fullPath;
    }

    private static string NormaliseLineEndings(string text)
    {
        // Unify CR+LF / CR / LF → Environment.NewLine
        // Also trim each line's trailing whitespace while preserving blank lines
        var lines = text
            .Replace("\r\n", "\n")
            .Replace("\r", "\n")
            .Split('\n')
            .Select(l => l.TrimEnd());

        return string.Join(Environment.NewLine, lines);
    }
}
