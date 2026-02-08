using ContractFlow.Core.Interfaces;
using UglyToad.PdfPig;

namespace ContractFlow.Infrastructure.Services;

public class TextExtractionService : ITextExtractionService
{
    private static readonly HashSet<string> TextContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "text/plain", "text/markdown", "application/json"
    };
    private static readonly HashSet<string> PdfContentTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf"
    };
    private static readonly string[] TextExtensions = { ".txt", ".md", ".json" };
    private static readonly string[] PdfExtensions = { ".pdf" };

    public bool Supports(string contentType, string fileName)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        return TextContentTypes.Contains(contentType) || TextExtensions.Contains(ext) ||
               PdfContentTypes.Contains(contentType) || PdfExtensions.Contains(ext);
    }

    public async Task<string> ExtractTextAsync(Stream fileStream, string contentType, string fileName, CancellationToken ct = default)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();
        if (PdfContentTypes.Contains(contentType) || PdfExtensions.Contains(ext))
            return ExtractPdf(fileStream);
        if (TextContentTypes.Contains(contentType) || TextExtensions.Contains(ext))
        {
            using var reader = new StreamReader(fileStream);
            return await reader.ReadToEndAsync(ct);
        }
        return string.Empty;
    }

    private static string ExtractPdf(Stream stream)
    {
        using var doc = PdfDocument.Open(stream, new UglyToad.PdfPig.Parser.ParsingOptions());
        var text = string.Join("\n", doc.GetPages().Select(p => p.Text));
        return string.IsNullOrWhiteSpace(text) ? "[No extractable text in PDF.]" : text;
    }
}
