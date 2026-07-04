using Application.DTOs.EnrollmentDto; // Номи папкаи DTO-ҳоро мувофиқи лоиҳаат ислоҳ кун
using Application.Results;

namespace BlazzorApp.Components.Interfaces;

public interface IEnrollmentServiceClient
{
    // GET api/enrollments/my - Гирифтани маҳкамҳои худи корбар
    Task<Result<List<GetEnrollmentDto>>> GetMyEnrollmentsAsync();

    // POST api/enrollments - Сохтани enrollment нав
    Task<Result<string>> CreateEnrollmentAsync(CreateEnrollmentDto dto);

    // PUT api/enrollments/{id}/progress - Янги кардани прогресс
    Task<Result<string>> UpdateProgressAsync(int id, UpdateEnrollmentDto dto);

    // DELETE api/enrollments/{id} - Нест кардан (танҳо барои Admin)
    Task<Result<string>> DeleteEnrollmentAsync(int id);
}