using Application.Common;
using Application.DTOs.EnrollmentDto;
using Application.Results;

namespace Application.Interfaces.Services;

public interface IEnrollmentService
{
    Task<Result<IEnumerable<GetEnrollmentDto>>> GetAllAsync();
    Task<PagedResult<GetEnrollmentDto>> GetFilteredAsync(EnrollmentFilterDto filter);

    Task<Result<GetEnrollmentDto?>> GetByIdAsync(int id);
    Task<Result<string>> CreateAsync(CreateEnrollmentDto dto);
    Task<Result<string>> UpdateAsync(int id, UpdateEnrollmentDto dto);
    Task<Result<string>> DeleteAsync(int id);
}
