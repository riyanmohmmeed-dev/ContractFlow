namespace ContractFlow.Core.Entities;

public class AuditLogEntry
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public string Action { get; set; } = string.Empty;  // Uploaded, StatusChanged, Approved, Rejected, etc.
    public string UserId { get; set; } = string.Empty;
    public string? Details { get; set; }
    public DateTime OccurredAt { get; set; }

    public Document Document { get; set; } = null!;
}
