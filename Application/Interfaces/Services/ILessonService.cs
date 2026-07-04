using Application.Common;
using Application.DTOs.LessonDto;
using Application.Results;

namespace Application.Interfaces.Services;

public interface ILessonService
{
    Task<Result<IEnumerable<GetLessonDto>>> GetAllAsync();
    Task<PagedResult<GetLessonDto>> GetFilteredAsync(LessonFilterDto filter);

    Task<Result<GetLessonDto?>> GetByIdAsync(int id);
    Task<Result<string>> CreateAsync(CreateLessonDto dto);
    Task<Result<string>> UpdateAsync(int id, UpdateLessonDto dto);
    Task<Result<string>> DeleteAsync(int id);
}
