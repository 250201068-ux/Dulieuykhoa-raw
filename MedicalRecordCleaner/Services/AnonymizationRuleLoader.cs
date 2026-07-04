using System.Text.Json;
using MedicalRecordCleaner.Models;

namespace MedicalRecordCleaner.Services;

/// <summary>
/// Loads anonymization rules from <c>anonymization-rules.json</c>
/// located next to the application executable.
/// </summary>
public sealed class AnonymizationRuleLoader
{
    private readonly Lazy<IReadOnlyList<AnonymizationRule>> _rules;

    public AnonymizationRuleLoader()
    {
        _rules = new Lazy<IReadOnlyList<AnonymizationRule>>(Load);
    }

    /// <summary>Returns the loaded rule list (cached after first call).</summary>
    public IReadOnlyList<AnonymizationRule> Rules => _rules.Value;

    private static IReadOnlyList<AnonymizationRule> Load()
    {
        var basePath = AppContext.BaseDirectory;
        var rulesPath = Path.Combine(basePath, "Resources", "anonymization-rules.json");

        if (!File.Exists(rulesPath))
            throw new FileNotFoundException("anonymization-rules.json not found.", rulesPath);

        var json = File.ReadAllText(rulesPath);
        var rules = JsonSerializer.Deserialize<List<AnonymizationRule>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return rules ?? new List<AnonymizationRule>();
    }
}
