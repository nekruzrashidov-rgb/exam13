using Microsoft.AspNetCore.Http;

namespace Application.Interfaces.Services;

public interface IFileService
{
    Task<string> UploadThumbnailAsync(IFormFile file, int courseId);
    Task<bool> DeleteFileAsync(string filePath);
}