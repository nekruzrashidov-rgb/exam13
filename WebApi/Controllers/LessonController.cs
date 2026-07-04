using Application.DTOs.LessonDto;
using Application.Interfaces.Services;
using Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Controllers;

namespace WebApi.Controllers;

[Route("api/courses/{courseId:int}/lessons")]
[ApiController]
public class LessonController(ILessonService lessonService) : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetAll(int courseId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null) 
    {
        // Истифодаи методи филтр барои баргардонидани дарсҳои ҳамин курс
        var filter = new LessonFilterDto
        {
            CourseId = courseId,
            Page = page,
            PageSize = pageSize,
            SearchTerm = search
        };
        var result = await lessonService.GetFilteredAsync(filter);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) 
    {
        var result = await lessonService.GetByIdAsync(id);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }

    [Authorize(Roles = "Instructor, Admin")]
    [HttpPost]
    public async Task<IActionResult> Create(int courseId, [FromBody] CreateLessonDto dto) 
    {
        // Кафолат медиҳем, ки дарс ба курси дуруст илова мешавад
        dto.CourseId = courseId;
        var result = await lessonService.CreateAsync(dto);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }

    [Authorize(Roles = "Instructor")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLessonDto dto) 
    {
        var result = await lessonService.UpdateAsync(id, dto);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }

    [Authorize(Roles = "Admin,Instructor")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) 
    {
        var result = await lessonService.DeleteAsync(id);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }
}