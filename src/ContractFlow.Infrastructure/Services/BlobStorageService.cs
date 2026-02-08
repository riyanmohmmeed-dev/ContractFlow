using System.Globalization;
using ContractFlow.Core.Interfaces;
using Azure.Storage.Blobs;
using Microsoft.Extensions.Options;

namespace ContractFlow.Infrastructure.Services;

public class BlobStorageOptions
{
    public const string Section = "BlobStorage";
    public string? ConnectionString { get; set; }
    public string ContainerName { get; set; } = "documents";
    /// <summary>When no Azure connection string, use this folder for local dev (e.g. ./uploads).</summary>
    public string? LocalFolder { get; set; }
}

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobStorageOptions _options;
    private readonly BlobContainerClient? _container;
    private readonly string _localFolder;

    public BlobStorageService(IOptions<BlobStorageOptions> options)
    {
        _options = options.Value;
        _localFolder = Path.GetFullPath(_options.LocalFolder ?? "uploads");
        if (!string.IsNullOrWhiteSpace(_options.ConnectionString))
        {
            var client = new BlobServiceClient(_options.ConnectionString);
            _container = client.GetBlobContainerClient(_options.ContainerName);
        }
        else
            _container = null;
    }

    public async Task<string> UploadAsync(Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        var path = $"{Guid.NewGuid():N}/{fileName}";
        if (_container != null)
        {
            await _container.CreateIfNotExistsAsync(cancellationToken: ct);
            var blob = _container.GetBlobClient(path);
            await blob.UploadAsync(content, new Azure.Storage.Blobs.Models.BlobHttpHeaders { ContentType = contentType }, cancellationToken: ct);
            return path;
        }
        var fullPath = Path.Combine(_localFolder, path);
        var dir = Path.GetDirectoryName(fullPath)!;
        Directory.CreateDirectory(dir);
        await using var file = File.Create(fullPath);
        await content.CopyToAsync(file, ct);
        return path;
    }

    public async Task<Stream> DownloadAsync(string blobPath, CancellationToken ct = default)
    {
        if (_container != null)
        {
            var blob = _container.GetBlobClient(blobPath);
            var response = await blob.DownloadStreamingAsync(cancellationToken: ct);
            return response.Value.Content;
        }
        var fullPath = Path.Combine(_localFolder, blobPath);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException("Blob not found.", blobPath);
        return new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
    }

    public Task DeleteAsync(string blobPath, CancellationToken ct = default)
    {
        if (_container != null)
        {
            var blob = _container.GetBlobClient(blobPath);
            return blob.DeleteIfExistsAsync(cancellationToken: ct);
        }
        var fullPath = Path.Combine(_localFolder, blobPath);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(string blobPath, CancellationToken ct = default)
    {
        if (_container != null)
        {
            var blob = _container.GetBlobClient(blobPath);
            return await blob.ExistsAsync(ct);
        }
        var fullPath = Path.Combine(_localFolder, blobPath);
        return File.Exists(fullPath);
    }
}
