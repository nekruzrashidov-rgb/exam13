using Application.DTOs.LessonDto;
using Application.Results;

namespace BlazzorApp.Components.Interfaces;

public interface ILessonServiceClient
{
    // 🔹 Гирифтани дарсҳои курс бо ID
    Task<Result<List<GetLessonDto>>> GetLessonsByCourseIdAsync(int courseId);

    // 🔹 Сохтани дарс (бо фиристодани courseId)
    Task<Result<string>> CreateLessonAsync(int courseId, CreateLessonDto dto);

    // 🔹 Янги кардани дарс
    Task<Result<string>> UpdateLessonAsync(int courseId, int id, UpdateLessonDto dto);

    // 🔹 Нест кардани дарс
    Task<Result<string>> DeleteLessonAsync(int courseId, int id);
}