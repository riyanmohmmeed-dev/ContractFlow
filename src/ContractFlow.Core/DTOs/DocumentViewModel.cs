using ContractFlow.Core.Entities;

namespace ContractFlow.Core.DTOs;

public class DocumentViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; }
    public int Version { get; set; }
    public string? Summary { get; set; }
    public string? RiskLevel { get; set; }
    public DateTime UploadedAt { get; set; }
    public DateTime LastModifiedAt { get; set; }
}

public class DocumentDetailViewModel : DocumentViewModel
{
    public string? ExtractedParties { get; set; }
    public string? ExtractedDates { get; set; }
    public string? KeyClauses { get; set; }
    public string? UploadedByUserId { get; set; }
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
}
