using ContractFlow.Core.Entities;
using ContractFlow.Core.Interfaces;
using ContractFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ContractFlow.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly AppDbContext _db;

    public AuditLogRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(AuditLogEntry entry, CancellationToken ct = default)
    {
        _db.AuditLogs.Add(entry);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<AuditLogEntry>> GetByDocumentIdAsync(Guid documentId, int take = 100, CancellationToken ct = default) =>
        await _db.AuditLogs.AsNoTracking()
            .Where(x => x.DocumentId == documentId)
            .OrderByDescending(x => x.OccurredAt)
            .Take(take)
            .ToListAsync(ct);
}
