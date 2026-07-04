using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Persistense.Services;

public class FileService : IFileService
{
    private readonly string _uploadPath;
    private readonly string _rootPath;

    public FileService()
    {
        _rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        _uploadPath = Path.Combine(_rootPath, "uploads", "thumbnails");

        if (!Directory.Exists(_uploadPath))
            Directory.CreateDirectory(_uploadPath);
    }

    public async Task<string> UploadThumbnailAsync(IFormFile file, int courseId)
    {
        if (file == null! || file.Length == 0)
            return string.Empty;

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(file.FileName).ToLower();

        if (!allowedExtensions.Contains(extension))
            throw new Exception("Only jpg, jpeg and png files are allowed");

        if (file.Length > 5 * 1024 * 1024)
            throw new Exception("File size must be less than 5MB");

        var fileName = $"{courseId}_{DateTime.UtcNow.Ticks}{extension}";
        var fullPath = Path.Combine(_uploadPath, fileName);

        using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        return $"/uploads/thumbnails/{fileName}";
    }

    public Task<bool> DeleteFileAsync(string filePath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return Task.FromResult(false);

            var relativePath = filePath.TrimStart('/', '\\');
            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, relativePath));

            if (!fullPath.StartsWith(_uploadPath, StringComparison.OrdinalIgnoreCase))
                return Task.FromResult(false);

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.FromResult(true);
        }
        catch
        {
            return Task.FromResult(false);
        }
    }
}