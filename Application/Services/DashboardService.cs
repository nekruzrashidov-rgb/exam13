using Application.DTOs.Dashboard;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class DashboardService(
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository,
    IReviewRepository reviewRepository,
    IUserRepository userRepository,
    IMemoryCache cache,
    ILogger<DashboardService> logger) : IDashboardService
{
    private const string SummaryCacheKey = "dashboard_summary";
    private const string TopCoursesCacheKey = "dashboard_topcourses";

    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        try
        {
            if (cache.TryGetValue(SummaryCacheKey, out DashboardSummaryDto? cached))
                return cached!;

            var coursesQuery = await courseRepository.GetAllAsync();
            var enrollmentsQuery = await enrollmentRepository.GetAllAsync();
            var usersQuery = await userRepository.GetAllAsync();
            var reviewsQuery = await reviewRepository.GetAllAsync();

            // ✅ ИСЛОҲОТ: Ҳар як дархостро пайдарпай бо await иҷро мекунем
            var totalCourses = await coursesQuery.CountAsync();
            var publishedCourses = await coursesQuery.CountAsync(c => c.IsPublished);
        
            var totalEnrollments = await enrollmentsQuery.CountAsync();
            var activeEnrollments = await enrollmentsQuery.CountAsync(e => e.Status == EnrollmentStatus.Active);
            var completedEnrollments = await enrollmentsQuery.CountAsync(e => e.Status == EnrollmentStatus.Completed);
        
            var totalStudents = await usersQuery.CountAsync(u => u.Role == "Student");
            var totalInstructors = await usersQuery.CountAsync(u => u.Role == "Instructor");
        
            var totalReviews = await reviewsQuery.CountAsync();

            var result = new DashboardSummaryDto
            {
                TotalCourses = totalCourses,
                PublishedCourses = publishedCourses,
                TotalStudents = totalStudents,
                TotalInstructors = totalInstructors,
                TotalEnrollments = totalEnrollments,
                ActiveEnrollments = activeEnrollments,
                CompletedEnrollments = completedEnrollments,
                TotalReviews = totalReviews
            };

            cache.Set(SummaryCacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting dashboard summary");
            return new DashboardSummaryDto();
        }
    }

    public async Task<List<TopCourseDto>> GetTopCoursesAsync(int count = 10)
    {
        try
        {
            var cacheKey = $"{TopCoursesCacheKey}_{count}";
            if (cache.TryGetValue(cacheKey, out List<TopCourseDto>? cached))
                return cached!;

            var enrollmentsQuery = await enrollmentRepository.GetAllAsync();
            var enrollmentsWithIncludes = enrollmentsQuery
                .Include(e => e.Course)
                    .ThenInclude(c => c.Instructor)
                .Include(e => e.Course)
                    .ThenInclude(c => c.Reviews)
                .AsNoTracking();

            var topCourses = await enrollmentsWithIncludes
                .GroupBy(e => e.Course)
                .Select(g => new TopCourseDto
                {
                    CourseId = g.Key.Id,
                    Title = g.Key.Title,
                    InstructorName = g.Key.Instructor.FullName,
                    EnrollmentCount = g.Count(),
                    CompletedCount = g.Count(e => e.Status == EnrollmentStatus.Completed),
                    AverageRating = g.Key.Reviews.Any()
                        ? g.Key.Reviews.Average(r => r.Rating)
                        : 0
                })
                .OrderByDescending(x => x.EnrollmentCount)
                .Take(count)
                .ToListAsync();

            cache.Set(cacheKey, topCourses, TimeSpan.FromMinutes(5));

            return topCourses;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting top courses");
            return new List<TopCourseDto>();
        }
    }
}