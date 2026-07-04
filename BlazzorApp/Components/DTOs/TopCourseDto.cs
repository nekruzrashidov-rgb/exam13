namespace BlazzorApp.Components.DTOs;

public class TopCourseDto
{
    public int CourseId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public int EnrollmentCount { get; set; }
    public int CompletedCount { get; set; }
    public double AverageRating { get; set; }
}