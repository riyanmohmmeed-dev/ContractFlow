namespace ContractFlow.Core.Interfaces;

public class AnalysisResult
{
    public string Summary { get; set; } = string.Empty;
    public string RiskLevel { get; set; } = "Unknown";  // Low, Medium, High
    public string? Parties { get; set; }
    public string? KeyDates { get; set; }
    public string? KeyClauses { get; set; }
    public string? RedFlags { get; set; }
}

public interface IContractAnalysisService
{
    Task<AnalysisResult> AnalyzeAsync(string documentText, CancellationToken ct = default);
    Task<string> SummarizeAsync(string documentText, CancellationToken ct = default);
    Task<string> AnswerQuestionAsync(string documentText, string question, CancellationToken ct = default);
}
