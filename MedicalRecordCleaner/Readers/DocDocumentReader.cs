using Microsoft.Extensions.Logging;
using MedicalRecordCleaner.Interfaces;
using System.Text;
using System.Text.RegularExpressions;

namespace MedicalRecordCleaner.Readers;

/// <summary>
/// Extracts text from legacy DOC (Word 97-2003) files using binary stream parsing.
/// Reads Unicode character sequences directly from the Word Binary Format.
/// </summary>
public sealed class DocDocumentReader : IDocumentReader
{
    // Minimum run length to be considered a real text segment
    private const int MinRunLength = 4;

    private readonly ILogger<DocDocumentReader> _logger;

    public DocDocumentReader(ILogger<DocDocumentReader> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc/>
    public string ExtractText(string filePath)
    {
        _logger.LogDebug("Reading DOC (binary): {File}", filePath);

        var bytes = File.ReadAllBytes(filePath);

        // Strategy 1: extract UTF-16 LE runs (Word stores text in UTF-16)
        var unicode = ExtractUnicode(bytes);
        if (unicode.Length > 50)
            return CleanDocText(unicode);

        // Strategy 2: fall back to ASCII/Latin runs
        var ascii = ExtractAscii(bytes);
        return CleanDocText(ascii);
    }

    /// <summary>Extracts readable UTF-16 LE character runs from raw bytes.</summary>
    private static string ExtractUnicode(byte[] data)
    {
        var sb = new StringBuilder();
        int i = 0;

        while (i + 1 < data.Length)
        {
            int ch = data[i] | (data[i + 1] << 8);

            if (IsPrintableUnicode(ch))
            {
                var run = new StringBuilder();
                while (i + 1 < data.Length)
                {
                    ch = data[i] | (data[i + 1] << 8);
                    if (!IsPrintableUnicode(ch)) break;
                    run.Append((char)ch);
                    i += 2;
                }
                if (run.Length >= MinRunLength)
                {
                    sb.AppendLine(run.ToString());
                }
            }
            else
            {
                i += 2;
            }
        }

        return sb.ToString();
    }

    /// <summary>Extracts printable ASCII runs as a fallback.</summary>
    private static string ExtractAscii(byte[] data)
    {
        var sb = new StringBuilder();
        var run = new StringBuilder();

        foreach (var b in data)
        {
            if (b >= 0x20 && b < 0x7F || b == 0x0A || b == 0x0D)
            {
                run.Append((char)b);
            }
            else
            {
                if (run.Length >= MinRunLength)
                    sb.AppendLine(run.ToString());
                run.Clear();
            }
        }
        if (run.Length >= MinRunLength)
            sb.AppendLine(run.ToString());

        return sb.ToString();
    }

    private static bool IsPrintableUnicode(int ch)
    {
        // Basic Latin, Latin Extended, Vietnamese range, CJK, punctuation
        return (ch >= 0x0020 && ch <= 0x007E)   // ASCII printable
            || (ch >= 0x00A0 && ch <= 0x024F)   // Latin extended
            || (ch >= 0x1E00 && ch <= 0x1EFF)   // Latin Extended Additional (Vietnamese)
            || ch == 0x000A || ch == 0x000D;     // LF / CR
    }

    /// <summary>Removes non-printable junk and deduplicates blank lines.</summary>
    private static string CleanDocText(string raw)
    {
        // Remove control chars except newline
        var clean = Regex.Replace(raw, @"[^\S\r\n\t]| +", " ");
        // Collapse 3+ consecutive blank lines to 1
        clean = Regex.Replace(clean, @"(\r?\n){3,}", "\n\n");
        return clean.Trim();
    }
}
