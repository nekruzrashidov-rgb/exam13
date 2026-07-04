using Application.Common;
using Application.DTOs.ReviewDto;
using Application.Results;

namespace Application.Interfaces.Services;

public interface IReviewService
{
    Task<Result<IEnumerable<GetReviewDto>>> GetAllAsync();
    Task<PagedResult<GetReviewDto>> GetFilteredAsync(ReviewFilterDto filter);

    Task<Result<GetReviewDto?>> GetByIdAsync(int id);
    Task<Result<string>> CreateAsync(CreateReviewDto dto);
    Task<Result<string>> UpdateAsync(int id, UpdateReviewDto dto);
    Task<Result<string>> DeleteAsync(int id);
}
