using System.Net.Http.Json;
using Application.DTOs.Dashboard;
using Application.Results;
using BlazzorApp.Components.Interfaces;

namespace BlazzorApp.Components.Services;

public class DashboardServiceClient(HttpClient httpClient) : IDashboardServiceClient
{
    public async Task<Result<DashboardSummaryDto>> GetSummaryAsync()
    {
        try
        {
            var response = await httpClient.GetAsync("api/dashboard/summary");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<DashboardSummaryDto>();
                return Result<DashboardSummaryDto>.Ok(data ?? new DashboardSummaryDto());
            }
            return Result<DashboardSummaryDto>.Fail("Failed to fetch dashboard summary.");
        }
        catch (Exception ex)
        {
            return Result<DashboardSummaryDto>.Fail(ex.Message);
        }
    }

    public async Task<Result<List<TopCourseDto>>> GetTopCoursesAsync(int count = 10)
    {
        try
        {
            var response = await httpClient.GetAsync($"api/dashboard/top-courses?count={count}");
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<List<TopCourseDto>>();
                return Result<List<TopCourseDto>>.Ok(data ?? new List<TopCourseDto>());
            }
            return Result<List<TopCourseDto>>.Fail("Failed to fetch top courses.");
        }
        catch (Exception ex)
        {
            return Result<List<TopCourseDto>>.Fail(ex.Message);
        }
    }
}