using ContractFlow.Core.Entities;

namespace ContractFlow.Core.Interfaces;

public interface IDocumentRepository
{
    Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Document>> GetAllAsync(string? userId = null, int skip = 0, int take = 50, CancellationToken ct = default);
    Task<IReadOnlyList<Document>> GetVersionsAsync(Guid documentId, CancellationToken ct = default);
    Task<Document> AddAsync(Document document, CancellationToken ct = default);
    Task UpdateAsync(Document document, CancellationToken ct = default);
    Task<int> CountAsync(string? userId = null, CancellationToken ct = default);
}
