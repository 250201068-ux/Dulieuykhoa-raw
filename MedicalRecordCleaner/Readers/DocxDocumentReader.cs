using Microsoft.Extensions.Logging;
using MedicalRecordCleaner.Interfaces;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;

namespace MedicalRecordCleaner.Readers;

/// <summary>
/// Extracts text from DOCX files using DocumentFormat.OpenXml,
/// preserving paragraph and table structure.
/// </summary>
public sealed class DocxDocumentReader : IDocumentReader
{
    private readonly ILogger<DocxDocumentReader> _logger;

    public DocxDocumentReader(ILogger<DocxDocumentReader> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc/>
    public string ExtractText(string filePath)
    {
        _logger.LogDebug("Reading DOCX: {File}", filePath);

        var sb = new StringBuilder();

        using var doc = WordprocessingDocument.Open(filePath, isEditable: false);
        var body = doc.MainDocumentPart?.Document?.Body;
        if (body is null) return string.Empty;

        foreach (var element in body.ChildElements)
        {
            switch (element)
            {
                case Paragraph para:
                    sb.AppendLine(para.InnerText);
                    break;

                case Table table:
                    ExtractTable(table, sb);
                    break;
            }
        }

        return sb.ToString().Trim();
    }

    private static void ExtractTable(Table table, StringBuilder sb)
    {
        foreach (var row in table.Elements<TableRow>())
        {
            var cells = row.Elements<TableCell>()
                           .Select(c => c.InnerText.Replace("\n", " ").Trim());
            sb.AppendLine(string.Join("\t", cells));
        }
        sb.AppendLine();
    }
}
