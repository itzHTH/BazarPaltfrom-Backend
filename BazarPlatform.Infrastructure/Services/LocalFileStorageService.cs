using BazarPlatform.Application.Common.Models;
using BazarPlatform.Application.Interfaces.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BazarPlatform.Infrastructure.Services;

public class LocalFileStorageService(
    IWebHostEnvironment webHostEnvironment,
    ILogger<LocalFileStorageService> logger)
    : IFileService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    private string WebRoot =>
        webHostEnvironment.WebRootPath
        ?? Path.Combine(webHostEnvironment.ContentRootPath, "wwwroot");

    public async Task<string> SaveAsync(
        UploadedFile file,
        string folderName,
        CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0 || file.Content == null)
            throw new ArgumentException("File is empty or not provided.");

        if (file.Length > MaxFileSizeBytes)
            throw new ArgumentException("File exceeds the 10MB limit.");

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
            throw new ArgumentException($"File type '{ext}' is not allowed.");

        var uploadsFolder = Path.Combine(WebRoot, folderName);
        Directory.CreateDirectory(uploadsFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{ext}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        await using (var fileStream = new FileStream(filePath, FileMode.Create))
        {
            if (file.Content.CanSeek) file.Content.Position = 0;
            await file.Content.CopyToAsync(fileStream, cancellationToken);
        }

        var cleanFolder = folderName.Replace("\\", "/").Trim('/');
        return $"/{cleanFolder}/{uniqueFileName}";
    }

    public Task DeleteAsync(string fileUrl)
    {
        if (string.IsNullOrWhiteSpace(fileUrl)) return Task.CompletedTask;

        try
        {
            var relativePath = fileUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var filePath = Path.Combine(WebRoot, relativePath);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                logger.LogInformation("File deleted: {FilePath}", filePath);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting file: {FileUrl}", fileUrl);
        }

        return Task.CompletedTask;
    }
}