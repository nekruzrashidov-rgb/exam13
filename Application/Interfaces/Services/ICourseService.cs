using Application.Common;
using Application.DTOs.CourseDto;
using Application.Results;

namespace Application.Interfaces.Services;

public interface ICourseService
{
    Task<Result<IEnumerable<GetCourseDto>>> GetAllAsync();
    Task<PagedResult<GetCourseDto>> GetFilteredAsync(CourseFilterDto filter);

    Task<Result<GetCourseDto?>> GetByIdAsync(int id);
    Task<Result<string>> CreateAsync(CreateCourseDto dto);
    Task<Result<string>> UpdateAsync(int id, UpdateCourseDto dto);
    Task<Result<string>> DeleteAsync(int id);
}
