using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ContractFlow.Core.Interfaces;
using Microsoft.Extensions.Options;

namespace ContractFlow.Infrastructure.Services;

public class OpenAIOptions
{
    public const string Section = "OpenAI";
    public string? ApiKey { get; set; }
    public string Model { get; set; } = "gpt-4o-mini";
    public string? BaseUrl { get; set; }  // optional for Azure OpenAI
}

public class OpenAIContractAnalysisService : IContractAnalysisService
{
    private readonly HttpClient _http;
    private readonly OpenAIOptions _options;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public OpenAIContractAnalysisService(HttpClient http, IOptions<OpenAIOptions> options)
    {
        _http = http;
        _options = options.Value;
        if (!string.IsNullOrEmpty(_options.ApiKey))
        {
            _http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _options.ApiKey);
            _http.BaseAddress = new Uri(_options.BaseUrl ?? "https://api.openai.com/v1/");
        }
    }

    public async Task<AnalysisResult> AnalyzeAsync(string documentText, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
            return GetPlaceholderAnalysis(documentText);

        var prompt = """
            Analyze this contract text and respond with a JSON object (only valid JSON, no markdown) with these exact keys:
            summary (short 2-3 sentence summary),
            risk_level (one of: Low, Medium, High),
            parties (comma-separated party names if found),
            key_dates (important dates if found),
            key_clauses (bullet list of important clause types),
            red_flags (any concerning terms or missing items).
            Contract text:
            """ + "\n\n" + (documentText.Trim().Length > 8000 ? documentText.Trim()[..8000] + "..." : documentText.Trim());

        var response = await ChatAsync(prompt, ct);
        try
        {
            var json = ExtractJson(response);
            var doc = JsonSerializer.Deserialize<JsonElement>(json, JsonOptions);
            return new AnalysisResult
            {
                Summary = GetString(doc, "summary") ?? "Summary not available.",
                RiskLevel = GetString(doc, "risk_level") ?? "Unknown",
                Parties = GetString(doc, "parties"),
                KeyDates = GetString(doc, "key_dates"),
                KeyClauses = GetString(doc, "key_clauses"),
                RedFlags = GetString(doc, "red_flags")
            };
        }
        catch
        {
            return new AnalysisResult
            {
                Summary = response.Length > 500 ? response[..500] + "..." : response,
                RiskLevel = "Unknown"
            };
        }
    }

    public async Task<string> SummarizeAsync(string documentText, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
            return "Summary (enable OpenAI key for real analysis): This document appears to be a contract. Configure OpenAI:ApiKey in appsettings for AI-powered summarization.";
        var prompt = "Summarize the following contract in 3-5 clear sentences. Focus on parties, main obligations, term, and key risks.\n\n" + Truncate(documentText, 6000);
        return await ChatAsync(prompt, ct);
    }

    public async Task<string> AnswerQuestionAsync(string documentText, string question, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_options.ApiKey))
            return "Configure OpenAI:ApiKey in appsettings to enable Q&A over this document.";
        var prompt = $"Based only on the following contract text, answer this question: {question}\n\nContract excerpt:\n{Truncate(documentText, 6000)}";
        return await ChatAsync(prompt, ct);
    }

    private async Task<string> ChatAsync(string prompt, CancellationToken ct)
    {
        var payload = new
        {
            model = _options.Model,
            messages = new[] { new { role = "user", content = prompt } },
            max_tokens = 1500
        };
        var res = await _http.PostAsJsonAsync("chat/completions", payload, ct);
        res.EnsureSuccessStatusCode();
        var root = await res.Content.ReadFromJsonAsync<JsonElement>(ct);
        return root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
    }

    private static string Truncate(string s, int max) => s.Length <= max ? s : s[..max] + "...";
    private static string? GetString(JsonElement e, string key) => e.TryGetProperty(key, out var p) ? p.GetString() : null;
    private static string ExtractJson(string response)
    {
        var start = response.IndexOf('{');
        var end = response.LastIndexOf('}');
        if (start >= 0 && end > start) return response[start..(end + 1)];
        return response;
    }

    private static AnalysisResult GetPlaceholderAnalysis(string text)
    {
        return new AnalysisResult
        {
            Summary = "Configure OpenAI:ApiKey in appsettings for AI-powered contract analysis.",
            RiskLevel = "Unknown",
            RedFlags = "Enable OpenAI to detect red flags."
        };
    }
}
