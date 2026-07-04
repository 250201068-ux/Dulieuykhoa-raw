using System.Text;
using System.Text.RegularExpressions;
using MedicalRecordCleaner.Interfaces;

namespace MedicalRecordCleaner.Services;

/// <summary>
/// Regex-based PII/PHI anonymizer — first implementation of <see cref="IAnonymizer"/>.
/// Rules are loaded from anonymization-rules.json and compiled once at startup.
/// </summary>
public sealed class RegexAnonymizer : IAnonymizer
{
    // Collapse runs of 2+ spaces inside a line (PDF extraction artefact)
    private static readonly Regex _multiSpace =
        new(@"(?<=\S) {2,}(?=\S)", RegexOptions.Compiled);

    private readonly IReadOnlyList<CompiledRule> _rules;

    public RegexAnonymizer(AnonymizationRuleLoader ruleLoader)
    {
        _rules = ruleLoader.Rules
            .Where(r => !string.IsNullOrWhiteSpace(r.Pattern))
            .Select(r => new CompiledRule(
                new Regex(r.Pattern,
                    RegexOptions.Compiled |
                    RegexOptions.Multiline |
                    RegexOptions.IgnoreCase |
                    RegexOptions.CultureInvariant),
                r.Replacement,
                r.UsePatientCase))
            .ToList();
    }

    /// <inheritdoc/>
    public string Anonymize(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;

        // 1. Normalise to NFC so Vietnamese diacritics are precomposed
        text = text.Normalize(NormalizationForm.FormC);

        // 2. Collapse excessive intra-word spaces produced by some PDF extractors
        text = _multiSpace.Replace(text, " ");

        // Per-document name → "Case XXXX" mapping so the same name gets the same ID
        var caseMap = new Dictionary<string, string>(StringComparer.CurrentCultureIgnoreCase);

        // 3. Apply each anonymization rule in order
        foreach (var rule in _rules)
        {
            if (rule.UsePatientCase)
            {
                text = rule.Regex.Replace(text, match =>
                {
                    // Use capture group 1 (the name value) as the dictionary key when available
                    var nameKey = (match.Groups.Count > 1 && match.Groups[1].Success)
                        ? match.Groups[1].Value.Trim()
                        : match.Value.Trim();

                    if (!caseMap.TryGetValue(nameKey, out var caseId))
                    {
                        caseId = $"Case {Random.Shared.Next(1000, 9999)}";
                        caseMap[nameKey] = caseId;
                    }

                    return rule.Replacement.Replace("{{CASE}}", caseId);
                });
            }
            else
            {
                text = rule.Regex.Replace(text, rule.Replacement);
            }
        }

        return text;
    }

    private sealed record CompiledRule(Regex Regex, string Replacement, bool UsePatientCase);
}

