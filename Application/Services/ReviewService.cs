using Application.Common;
using Application.DTOs.ReviewDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Application.Services;

public class ReviewService(
    IReviewRepository reviewRepository,
    IMemoryCache cache,
    ILogger<ReviewService> logger) : IReviewService
{
    private const string AllReviewsCacheKey = "reviews_all";

    public async Task<Result<IEnumerable<GetReviewDto>>> GetAllAsync()
    {
        try
        {
            if (cache.TryGetValue(AllReviewsCacheKey, out Result<IEnumerable<GetReviewDto>>? cached))
                return cached!;

            var query = await reviewRepository.GetAllAsync();
            var reviews = await query
                .Select(r => new GetReviewDto
                {
                    Id = r.Id,
                    CourseId = r.CourseId,
                    CourseTitle = r.Course.Title,
                    StudentId = r.StudentId,
                    StudentName = r.Student.User.FullName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            var result = Result<IEnumerable<GetReviewDto>>.Ok(reviews);
            cache.Set(AllReviewsCacheKey, result, TimeSpan.FromMinutes(10));

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all reviews");
            return Result<IEnumerable<GetReviewDto>>.Fail("Error retrieving reviews from database");
        }
    }

    public async Task<PagedResult<GetReviewDto>> GetFilteredAsync(ReviewFilterDto filter)
    {
        try
        {
            var query = await reviewRepository.GetAllAsync();

            if (filter.CourseId.HasValue)
                query = query.Where(r => r.CourseId == filter.CourseId.Value);

            var totalCount = await query.CountAsync();

            var reviews = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(r => new GetReviewDto
                {
                    Id = r.Id,
                    CourseId = r.CourseId,
                    CourseTitle = r.Course.Title,
                    StudentId = r.StudentId,
                    StudentName = r.Student.User.FullName,
                    Rating = r.Rating,
                    Comment = r.Comment,
                    CreatedAt = r.CreatedAt
                })
                .ToListAsync();

            return PagedResult<GetReviewDto>.Ok(reviews, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync for reviews");
            throw;
        }
    }

    public async Task<Result<GetReviewDto?>> GetByIdAsync(int id)
    {
        try
        {
            var review = await reviewRepository.GetByIdAsync(id);
            if (review == null)
                return Result<GetReviewDto?>.Fail("Review not found");

            var dto = new GetReviewDto
            {
                Id = review.Id,
                CourseId = review.CourseId,
                CourseTitle = review.Course.Title,
                StudentId = review.StudentId,
                StudentName = review.Student.User.FullName,
                Rating = review.Rating,
                Comment = review.Comment,
                CreatedAt = review.CreatedAt
            };

            return Result<GetReviewDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting review by id {Id}", id);
            return Result<GetReviewDto?>.Fail("Error retrieving review");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateReviewDto dto)
    {
        try
        {
            if (dto.CourseId <= 0)
                return Result<string>.Fail("CourseId is required");

            if (dto.StudentId <= 0)
                return Result<string>.Fail("StudentId is required");

            if (string.IsNullOrWhiteSpace(dto.Comment))
                return Result<string>.Fail("Comment is required");

            if (dto.Rating < 1 || dto.Rating > 5)
                return Result<string>.Fail("Rating must be between 1 and 5");

            var query = await reviewRepository.GetAllAsync();
            var existing = await query
                .Where(r => r.CourseId == dto.CourseId && r.StudentId == dto.StudentId)
                .FirstOrDefaultAsync();

            if (existing != null)
                return Result<string>.Fail("You have already reviewed this course");

            var review = new Review
            {
                CourseId = dto.CourseId,
                StudentId = dto.StudentId,
                Rating = dto.Rating,
                Comment = dto.Comment
            };

            await reviewRepository.AddAsync(review);
            cache.Remove(AllReviewsCacheKey);

            return Result<string>.Ok("Review created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating review. DTO: {@Dto}", dto);
            return Result<string>.Fail("Error creating review");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateReviewDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Comment))
                return Result<string>.Fail("Comment is required");

            if (dto.Rating < 1 || dto.Rating > 5)
                return Result<string>.Fail("Rating must be between 1 and 5");

            var existing = await reviewRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Review not found");

            existing.Rating = dto.Rating;
            existing.Comment = dto.Comment;

            await reviewRepository.UpdateAsync(existing);
            cache.Remove(AllReviewsCacheKey);

            return Result<string>.Ok("Review updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating review {Id}", id);
            return Result<string>.Fail("Error updating review");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await reviewRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Review not found");

            await reviewRepository.DeleteAsync(existing);
            cache.Remove(AllReviewsCacheKey);

            return Result<string>.Ok("Review deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting review {Id}", id);
            return Result<string>.Fail("Error deleting review");
        }
    }
}
