namespace ContractFlow.Core.Interfaces;

public interface ITextExtractionService
{
    Task<string> ExtractTextAsync(Stream fileStream, string contentType, string fileName, CancellationToken ct = default);
    bool Supports(string contentType, string fileName);
}
