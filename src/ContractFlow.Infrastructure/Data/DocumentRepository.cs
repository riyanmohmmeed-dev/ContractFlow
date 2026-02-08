using ContractFlow.Core.Entities;
using ContractFlow.Core.Interfaces;
using ContractFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContractFlow.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _db;

    public DocumentRepository(AppDbContext db) => _db = db;

    public async Task<Document?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _db.Documents
            .Include(x => x.ParentDocument)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Document>> GetAllAsync(string? userId = null, int skip = 0, int take = 50, CancellationToken ct = default)
    {
        var query = _db.Documents.AsNoTracking().Where(x => x.ParentDocumentId == null).OrderByDescending(x => x.LastModifiedAt);
        if (!string.IsNullOrEmpty(userId))
            query = query.Where(x => x.UploadedByUserId == userId);
        return await query.Skip(skip).Take(take).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Document>> GetVersionsAsync(Guid documentId, CancellationToken ct = default) =>
        await _db.Documents.AsNoTracking()
            .Where(x => x.ParentDocumentId == documentId || x.Id == documentId)
            .OrderBy(x => x.Version)
            .ToListAsync(ct);

    public async Task<Document> AddAsync(Document document, CancellationToken ct = default)
    {
        _db.Documents.Add(document);
        await _db.SaveChangesAsync(ct);
        return document;
    }

    public async Task UpdateAsync(Document document, CancellationToken ct = default)
    {
        _db.Documents.Update(document);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<int> CountAsync(string? userId = null, CancellationToken ct = default)
    {
        var query = _db.Documents.Where(x => x.ParentDocumentId == null);
        if (!string.IsNullOrEmpty(userId))
            query = query.Where(x => x.UploadedByUserId == userId);
        return await query.CountAsync(ct);
    }
}
