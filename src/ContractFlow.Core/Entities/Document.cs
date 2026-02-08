namespace ContractFlow.Core.Entities;

public class Document
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string BlobPath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public int Version { get; set; } = 1;
    public string? Summary { get; set; }
    public string? RiskLevel { get; set; }  // Low, Medium, High - from AI
    public string? ExtractedParties { get; set; }
    public string? ExtractedDates { get; set; }
    public string? KeyClauses { get; set; }
    public string? UploadedByUserId { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime LastModifiedAt { get; set; }
    public Guid? ParentDocumentId { get; set; }

    public Document? ParentDocument { get; set; }
    public ICollection<Document> Versions { get; set; } = new List<Document>();
    public ICollection<AuditLogEntry> AuditLogs { get; set; } = new List<AuditLogEntry>();
}
