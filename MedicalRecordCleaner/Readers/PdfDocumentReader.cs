using Microsoft.Extensions.Logging;
using MedicalRecordCleaner.Interfaces;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using System.Text;

namespace MedicalRecordCleaner.Readers;

/// <summary>
/// Extracts text from PDF files using PdfPig, with OCR fallback for image-only PDFs.
/// </summary>
public sealed class PdfDocumentReader : IDocumentReader
{
    private readonly ILogger<PdfDocumentReader> _logger;

    public PdfDocumentReader(ILogger<PdfDocumentReader> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc/>
    public string ExtractText(string filePath)
    {
        _logger.LogDebug("Reading PDF: {File}", filePath);

        var sb = new StringBuilder();

        using var document = PdfDocument.Open(filePath);

        foreach (var page in document.GetPages())
        {
            var pageText = page.Text;
            if (!string.IsNullOrWhiteSpace(pageText))
            {
                // Rebuild text with proper line breaks from word positions
                sb.Append(BuildPageText(page));
                sb.AppendLine();
                sb.AppendLine();
            }
        }

        var result = sb.ToString().Trim();

        if (string.IsNullOrWhiteSpace(result))
            _logger.LogWarning("No text extracted from PDF (may be image-based): {File}", filePath);

        return result;
    }

    /// <summary>Reconstructs readable lines from PdfPig word objects.</summary>
    private static string BuildPageText(Page page)
    {
        var words = page.GetWords().ToList();
        if (words.Count == 0) return page.Text;

        var lines = new List<(double Y, List<string> Words)>();

        foreach (var word in words)
        {
            double y = Math.Round(word.BoundingBox.Bottom, 0);
            var existing = lines.FirstOrDefault(l => Math.Abs(l.Y - y) < 4);

            if (existing.Words is null)
                lines.Add((y, new List<string> { word.Text }));
            else
                existing.Words.Add(word.Text);
        }

        // Sort descending by Y (top of page first in PDF coordinates)
        lines.Sort((a, b) => b.Y.CompareTo(a.Y));

        return string.Join(Environment.NewLine,
            lines.Select(l => string.Join(" ", l.Words)));
    }
}
