using ContractFlow.Core.Entities;
using ContractFlow.Core.Interfaces;
using ContractFlow.Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ContractFlow.Web.Controllers;

public class DocumentsController : Controller
{
    private readonly IDocumentRepository _documents;
    private readonly IBlobStorageService _blob;
    private readonly IContractAnalysisService _analysis;
    private readonly ITextExtractionService _textExtraction;
    private readonly IAuditLogRepository _audit;

    public DocumentsController(
        IDocumentRepository documents,
        IBlobStorageService blob,
        IContractAnalysisService analysis,
        ITextExtractionService textExtraction,
        IAuditLogRepository audit)
    {
        _documents = documents;
        _blob = blob;
        _analysis = analysis;
        _textExtraction = textExtraction;
        _audit = audit;
    }

    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        var skip = (page - 1) * pageSize;
        var list = await _documents.GetAllAsync(userId: null, skip, pageSize, ct);
        var total = await _documents.CountAsync(ct);
        ViewBag.TotalCount = total;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
        var model = list.Select(MapToViewModel).ToList();
        return View(model);
    }

    [HttpGet]
    public IActionResult Upload() => View();

    [HttpPost]
    [RequestSizeLimit(20 * 1024 * 1024)] // 20 MB
    public async Task<IActionResult> Upload(IFormFile file, string? title, CancellationToken ct = default)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("file", "Please select a file.");
            return View();
        }
        var userId = User.Identity?.Name ?? "anonymous";
        string documentText;
        using (var stream = file.OpenReadStream())
        {
            if (!_textExtraction.Supports(file.ContentType, file.FileName))
            {
                ModelState.AddModelError("file", "Unsupported file type. Use PDF or text files (.txt, .md).");
                return View();
            }
            documentText = await _textExtraction.ExtractTextAsync(stream, file.ContentType, file.FileName, ct);
        }
        string blobPath;
        await using (var stream = file.OpenReadStream())
            blobPath = await _blob.UploadAsync(stream, file.FileName, file.ContentType, ct);

        var doc = new Document
        {
            Id = Guid.NewGuid(),
            Title = title?.Trim() ?? Path.GetFileNameWithoutExtension(file.FileName),
            FileName = file.FileName,
            BlobPath = blobPath,
            ContentType = file.ContentType,
            FileSizeBytes = file.Length,
            Status = DocumentStatus.Draft,
            Version = 1,
            UploadedByUserId = userId,
            UploadedAt = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
        await _documents.AddAsync(doc, ct);
        await _audit.AddAsync(new AuditLogEntry
        {
            Id = Guid.NewGuid(),
            DocumentId = doc.Id,
            Action = "Uploaded",
            UserId = userId,
            Details = file.FileName,
            OccurredAt = DateTime.UtcNow
        }, ct);

        TempData["Message"] = "Document uploaded. You can run AI analysis from the document detail page.";
        return RedirectToAction(nameof(Detail), new { id = doc.Id });
    }

    public async Task<IActionResult> Detail(Guid id, CancellationToken ct = default)
    {
        var doc = await _documents.GetByIdAsync(id, ct);
        if (doc == null) return NotFound();
        var logs = await _audit.GetByDocumentIdAsync(id, 20, ct);
        ViewBag.AuditLogs = logs;
        return View(MapToDetailViewModel(doc));
    }

    [HttpPost]
    public async Task<IActionResult> Analyze(Guid id, CancellationToken ct = default)
    {
        var doc = await _documents.GetByIdAsync(id, ct);
        if (doc == null) return NotFound();
        string text;
        await using (var stream = await _blob.DownloadAsync(doc.BlobPath, ct))
            text = await _textExtraction.ExtractTextAsync(stream, doc.ContentType, doc.FileName, ct);
        if (string.IsNullOrWhiteSpace(text))
        {
            TempData["Error"] = "Could not extract text from this file.";
            return RedirectToAction(nameof(Detail), new { id });
        }
        var result = await _analysis.AnalyzeAsync(text, ct);
        doc.Summary = result.Summary;
        doc.RiskLevel = result.RiskLevel;
        doc.ExtractedParties = result.Parties;
        doc.ExtractedDates = result.KeyDates;
        doc.KeyClauses = result.KeyClauses;
        doc.LastModifiedAt = DateTime.UtcNow;
        await _documents.UpdateAsync(doc, ct);
        await _audit.AddAsync(new AuditLogEntry
        {
            Id = Guid.NewGuid(),
            DocumentId = doc.Id,
            Action = "Analyzed",
            UserId = User.Identity?.Name ?? "anonymous",
            Details = $"Risk: {result.RiskLevel}",
            OccurredAt = DateTime.UtcNow
        }, ct);
        TempData["Message"] = "AI analysis complete.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [HttpPost]
    public async Task<IActionResult> UpdateStatus(Guid id, DocumentStatus status, CancellationToken ct = default)
    {
        var doc = await _documents.GetByIdAsync(id, ct);
        if (doc == null) return NotFound();
        var previous = doc.Status;
        doc.Status = status;
        doc.LastModifiedAt = DateTime.UtcNow;
        if (status == DocumentStatus.Approved)
        {
            doc.ApprovedByUserId = User.Identity?.Name ?? "anonymous";
            doc.ApprovedAt = DateTime.UtcNow;
        }
        await _documents.UpdateAsync(doc, ct);
        await _audit.AddAsync(new AuditLogEntry
        {
            Id = Guid.NewGuid(),
            DocumentId = doc.Id,
            Action = "StatusChanged",
            UserId = User.Identity?.Name ?? "anonymous",
            Details = $"{previous} → {status}",
            OccurredAt = DateTime.UtcNow
        }, ct);
        TempData["Message"] = "Status updated.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    public async Task<IActionResult> Download(Guid id, CancellationToken ct = default)
    {
        var doc = await _documents.GetByIdAsync(id, ct);
        if (doc == null) return NotFound();
        var stream = await _blob.DownloadAsync(doc.BlobPath, ct);
        return File(stream, doc.ContentType, doc.FileName);
    }

    /// <summary>
    /// RAG-style Q&A: ask a question about this document; answer is generated from document text via OpenAI.
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> AskQuestion(Guid id, string question, CancellationToken ct = default)
    {
        var doc = await _documents.GetByIdAsync(id, ct);
        if (doc == null) return NotFound();
        if (string.IsNullOrWhiteSpace(question))
        {
            TempData["Error"] = "Please enter a question.";
            return RedirectToAction(nameof(Detail), new { id });
        }
        string text;
        await using (var stream = await _blob.DownloadAsync(doc.BlobPath, ct))
            text = await _textExtraction.ExtractTextAsync(stream, doc.ContentType, doc.FileName, ct);
        if (string.IsNullOrWhiteSpace(text))
        {
            TempData["Error"] = "Could not extract text from this file.";
            return RedirectToAction(nameof(Detail), new { id });
        }
        var answer = await _analysis.AnswerQuestionAsync(text, question.Trim(), ct);
        TempData["AskedQuestion"] = question.Trim();
        TempData["Answer"] = answer;
        return RedirectToAction(nameof(Detail), new { id });
    }

    private static DocumentViewModel MapToViewModel(Document d) => new()
    {
        Id = d.Id,
        Title = d.Title,
        FileName = d.FileName,
        Status = d.Status,
        Version = d.Version,
        Summary = d.Summary,
        RiskLevel = d.RiskLevel,
        UploadedAt = d.UploadedAt,
        LastModifiedAt = d.LastModifiedAt
    };

    private static DocumentDetailViewModel MapToDetailViewModel(Document d) => new()
    {
        Id = d.Id,
        Title = d.Title,
        FileName = d.FileName,
        Status = d.Status,
        Version = d.Version,
        Summary = d.Summary,
        RiskLevel = d.RiskLevel,
        UploadedAt = d.UploadedAt,
        LastModifiedAt = d.LastModifiedAt,
        ExtractedParties = d.ExtractedParties,
        ExtractedDates = d.ExtractedDates,
        KeyClauses = d.KeyClauses,
        UploadedByUserId = d.UploadedByUserId,
        ApprovedByUserId = d.ApprovedByUserId,
        ApprovedAt = d.ApprovedAt
    };
}
