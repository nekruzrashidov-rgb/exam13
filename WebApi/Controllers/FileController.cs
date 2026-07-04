using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/files")]
public class FileController : ControllerBase
{
    private readonly IFileService _fileService;

    public FileController(IFileService fileService)
    {
        _fileService = fileService;
    }

    [HttpPost("thumbnail/{courseId:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadThumbnail(int courseId, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File is empty or not provided.");

        try
        {
            var path = await _fileService.UploadThumbnailAsync(file, courseId);

            if (string.IsNullOrEmpty(path))
                return BadRequest("File could not be uploaded.");

            return Ok(new { filePath = path });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("delete")]
    public async Task<IActionResult> DeleteFile([FromQuery] string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return BadRequest("filePath is required.");

        var result = await _fileService.DeleteFileAsync(filePath);

        if (!result)
            return NotFound(new { message = "File not found or could not be deleted." });

        return Ok(new { message = "File deleted successfully." });
    }
}