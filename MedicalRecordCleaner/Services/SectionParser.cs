using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MedicalRecordCleaner.Models;

namespace MedicalRecordCleaner.Services;

/// <summary>
/// Splits anonymised medical-record text into named clinical sections.
/// Detection strips Vietnamese diacritics so tone/accent variants all map
/// to the same ASCII keyword pattern.
/// </summary>
public sealed class SectionParser
{
    // Optional numbering prefix before section titles (I., 1., A., etc.)
    private static readonly Regex PrefixRx =
        new(@"^\s*(?:[IVXivx]+\.|[0-9]+\.|[A-Ea-e]\.)\s*", RegexOptions.Compiled);

    // Separator chars that may follow a header keyword on the same line
    private static readonly char[] SepChars = [':', '-', '–', '—', ' ', '\t'];

    // Ordered by typical appearance in a Vietnamese YHCT medical record.
    // Patterns are anchored at ^ and run on ASCII-only, lower-cased text
    // produced by StripDiacritics().
    private static readonly (string DisplayName, Regex Rx)[] Sections =
        BuildSections();

    // ── public API ───────────────────────────────────────────────────────────

    /// <summary>
    /// Parses <paramref name="text"/> into clinical sections.
    /// Content before the first header is collected under "THÔNG TIN CHUNG".
    /// If a header line has inline content (e.g. "Bệnh sử: …"), that content
    /// becomes the first line of the new section.
    /// </summary>
    public IReadOnlyList<MedicalSection> Parse(string text)
    {
        var result  = new List<MedicalSection>();
        var lines   = text.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');

        string currentName    = "THÔNG TIN CHUNG";
        var    currentContent = new StringBuilder();

        foreach (var raw in lines)
        {
            if (TryMatchHeader(raw, out var sectionName, out var inlineRemainder))
            {
                Flush(result, currentName, currentContent);
                currentName = sectionName;
                currentContent.Clear();

                // Any text on the same line after the keyword belongs to this section
                if (!string.IsNullOrWhiteSpace(inlineRemainder))
                    currentContent.AppendLine(inlineRemainder);
            }
            else
            {
                currentContent.AppendLine(raw);
            }
        }

        Flush(result, currentName, currentContent);
        return result;
    }

    // ── private helpers ──────────────────────────────────────────────────────

    private static void Flush(List<MedicalSection> list, string name, StringBuilder sb)
    {
        var body = sb.ToString().Trim();
        if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(body))
            list.Add(new MedicalSection { Name = name, Content = body });
    }

    private static bool TryMatchHeader(
        string raw,
        out string sectionName,
        out string inlineRemainder)
    {
        var trimmed = raw.Trim();

        // Section headers are short — skip obvious prose lines early
        if (trimmed.Length > 100)
        {
            sectionName = inlineRemainder = string.Empty;
            return false;
        }

        // Remove leading numbering prefix (I., 1., A., …), strip diacritics, lower-case
        var withoutPrefix = PrefixRx.Replace(trimmed, "");
        var stripped      = StripDiacritics(withoutPrefix).ToLowerInvariant();

        foreach (var (name, rx) in Sections)
        {
            var m = rx.Match(stripped);
            if (!m.Success) continue;

            sectionName = name;

            // Everything after the matched keyword (and optional sep chars) is inline content
            var afterMatch = withoutPrefix[(m.Index + m.Length)..].TrimStart(SepChars);
            inlineRemainder = afterMatch.Trim();
            return true;
        }

        sectionName = inlineRemainder = string.Empty;
        return false;
    }

    /// <summary>
    /// Removes Unicode combining marks AND maps Vietnamese-specific base letters
    /// (đ ă â ê ô ơ ư) to plain ASCII so patterns can be written without diacritics.
    /// </summary>
    private static string StripDiacritics(string text)
    {
        var decomposed = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        foreach (var ch in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)
                continue;
            sb.Append(ch);
        }

        return sb.ToString()
            .Replace('đ', 'd').Replace('Đ', 'D')
            .Replace('ă', 'a').Replace('Ă', 'A')
            .Replace('â', 'a').Replace('Â', 'A')
            .Replace('ê', 'e').Replace('Ê', 'E')
            .Replace('ô', 'o').Replace('Ô', 'O')
            .Replace('ơ', 'o').Replace('Ơ', 'O')
            .Replace('ư', 'u').Replace('Ư', 'U');
    }

    private static (string, Regex)[] BuildSections()
    {
        // All patterns:
        //   • anchored at ^ so they match only from the start of the stripped line
        //   • run on ASCII-only lower-cased input (after StripDiacritics + ToLower)
        //   • compiled for speed
        const RegexOptions Opts = RegexOptions.Compiled | RegexOptions.IgnoreCase;

        var defs = new (string Name, string Pat)[]
        {
            // ── Administrative ──────────────────────────────────────────────
            ("HÀNH CHÍNH",
             @"^hanh\s*cha?nh"),

            // ── Chief complaint ─────────────────────────────────────────────
            ("LÝ DO VÀO VIỆN",
             @"^ly\s*do\s*(vao|nhap)\s*vien"),

            // ── Present illness ─────────────────────────────────────────────
            ("BỆNH SỬ",
             @"^benh\s*su\b"),

            // ── Admission status ────────────────────────────────────────────
            ("TÌNH TRẠNG LÚC NHẬP VIỆN",
             @"^tinh\s*trang\s*luc\s*nhap"),

            // ── Past history ────────────────────────────────────────────────
            ("TIỀN CĂN",
             @"^tien\s*(can|su)\b"),

            // ── Review of systems ───────────────────────────────────────────
            ("LƯỢC QUA CÁC CƠ QUAN",
             @"^luoc\s*qua"),

            // ── Physical exam ───────────────────────────────────────────────
            ("KHÁM LÂM SÀNG",
             @"^kham\s*(lam\s*sang|thuc\s*the)"),

            // ── Case summary ────────────────────────────────────────────────
            ("TÓM TẮT BỆNH ÁN",
             @"^tom\s*tat\s*benh\s*an"),

            // ── Lab / investigations ────────────────────────────────────────
            ("CẬN LÂM SÀNG",
             @"^(can\s*lam\s*sang|xet\s*nghiem)"),

            // ── Diagnosis ───────────────────────────────────────────────────
            ("CHẨN ĐOÁN",
             @"^chan\s*doan"),

            // ── Treatment ───────────────────────────────────────────────────
            ("ĐIỀU TRỊ",
             @"^(dieu\s*tri|ke\s*hoach\s*dieu)"),

            // ── Traditional medicine ────────────────────────────────────────
            ("PHẦN YHCT",
             @"^(phan\s*yhct|y\s*hoc\s*co\s*truyen)"),

            // ── Progress notes ──────────────────────────────────────────────
            ("TIẾN TRIỂN",
             @"^tien\s*trien"),

            // ── Discharge ───────────────────────────────────────────────────
            ("RA VIỆN",
             @"^(ra|xuat)\s*vien"),
        };

        return defs
            .Select(d => (d.Name, new Regex(d.Pat, Opts)))
            .ToArray();
    }
}
