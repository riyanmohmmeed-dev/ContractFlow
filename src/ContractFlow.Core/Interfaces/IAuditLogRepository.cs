using ContractFlow.Core.Entities;

namespace ContractFlow.Core.Interfaces;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLogEntry entry, CancellationToken ct = default);
    Task<IReadOnlyList<AuditLogEntry>> GetByDocumentIdAsync(Guid documentId, int take = 100, CancellationToken ct = default);
}
