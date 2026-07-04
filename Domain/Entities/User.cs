namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "Student";
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public Student? StudentProfile { get; set; }
    public ICollection<Course> CreatedCourses { get; set; } = new List<Course>();
    public string ResetCode { get; set; } = "";
    public DateTime ResetCodeExpiresAt { get; set; }
}