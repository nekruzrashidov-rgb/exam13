using Application.DTOs.Dashboard;
using Application.Results;

namespace BlazzorApp.Components.Interfaces;

public interface IDashboardServiceClient
{
    Task<Result<DashboardSummaryDto>> GetSummaryAsync();
    Task<Result<List<TopCourseDto>>> GetTopCoursesAsync(int count = 10);
}