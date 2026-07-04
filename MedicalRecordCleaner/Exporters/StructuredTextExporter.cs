using System.Text;
using MedicalRecordCleaner.Interfaces;
using MedicalRecordCleaner.Services;

namespace MedicalRecordCleaner.Exporters;

/// <summary>
/// Exports anonymised text as a structured UTF-8 text file where each
/// clinical section is clearly delimited by a banner header.
/// </summary>
public sealed class StructuredTextExporter : IFileExporter
{
    private static readonly Encoding Utf8NoBom =
        new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    private const int BannerWidth = 72;

    private readonly SectionParser _parser;

    public StructuredTextExporter(SectionParser parser)
    {
        _parser = parser;
    }

    /// <inheritdoc/>
    public string Export(string content, string outputFolder, int sequenceNumber)
    {
        Directory.CreateDirectory(outputFolder);

        var fileName = $"Case_{sequenceNumber:D6}.txt";
        var fullPath = Path.Combine(outputFolder, fileName);

        var sections = _parser.Parse(content);
        var output   = BuildStructuredText(sequenceNumber, sections);

        File.WriteAllText(fullPath, output, Utf8NoBom);
        return fullPath;
    }

    // ── formatting helpers ───────────────────────────────────────────────────

    private static string BuildStructuredText(
        int sequenceNumber,
        IReadOnlyList<MedicalRecordCleaner.Models.MedicalSection> sections)
    {
        var sb = new StringBuilder();

        // ── Document header ─────────────────────────────────────────────────
        var caseLabel = $"  CASE_{sequenceNumber:D6}";
        sb.AppendLine(new string('═', BannerWidth));
        sb.AppendLine(caseLabel);
        sb.AppendLine(new string('═', BannerWidth));
        sb.AppendLine();

        // ── Sections ────────────────────────────────────────────────────────
        int sectionIndex = 1;
        foreach (var section in sections)
        {
            // Skip entirely empty sections
            if (string.IsNullOrWhiteSpace(section.Content) &&
                string.IsNullOrWhiteSpace(section.Name))
                continue;

            // Section banner
            var title = $"  {ToRoman(sectionIndex)}.  {section.Name}";
            sb.AppendLine(new string('─', BannerWidth));
            sb.AppendLine(title);
            sb.AppendLine(new string('─', BannerWidth));

            // Body – clean up blank lines (max 1 consecutive)
            var body = CollapseBlankLines(section.Content);
            if (!string.IsNullOrWhiteSpace(body))
            {
                sb.AppendLine(body);
            }
            sb.AppendLine();

            sectionIndex++;
        }

        return sb.ToString();
    }

    private static string CollapseBlankLines(string text)
    {
        var lines = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
        var result = new StringBuilder();
        bool prevBlank = false;

        foreach (var line in lines)
        {
            bool isBlank = string.IsNullOrWhiteSpace(line);
            if (isBlank && prevBlank) continue; // skip second+ consecutive blank
            result.AppendLine(line.TrimEnd());
            prevBlank = isBlank;
        }

        return result.ToString().Trim();
    }

    private static string ToRoman(int n) => n switch
    {
        1  => "I",   2  => "II",  3  => "III", 4  => "IV",
        5  => "V",   6  => "VI",  7  => "VII", 8  => "VIII",
        9  => "IX",  10 => "X",   11 => "XI",  12 => "XII",
        13 => "XIII",14 => "XIV", 15 => "XV",
        _  => n.ToString()
    };
}
