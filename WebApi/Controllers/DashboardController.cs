using Application.DTOs.Dashboard;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        var summary = await dashboardService.GetSummaryAsync();
        return Ok(summary);
    }

    [HttpGet("top-courses")]
    public async Task<ActionResult<List<TopCourseDto>>> GetTopCourses([FromQuery] int count = 10)
    {
        var topCourses = await dashboardService.GetTopCoursesAsync(count);
        return Ok(topCourses);
    }
}