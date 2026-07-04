using Application.Common;
using Application.DTOs.CourseDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CourseService(
    ICourseRepository courseRepository,
    IMemoryCache cache,
    ILogger<CourseService> logger) : ICourseService
{
    private const string AllCoursesCacheKey = "courses_all";

    public async Task<Result<IEnumerable<GetCourseDto>>> GetAllAsync()
    {
        try
        {
            if (cache.TryGetValue(AllCoursesCacheKey, out Result<IEnumerable<GetCourseDto>>? cached))
                return cached!;

            var query = await courseRepository.GetAllAsync();
            var courses = await query
                .Select(c => new GetCourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ThumbnailPath = c.ThumbnailPath,
                    Price = c.Price,
                    Level = c.Level.ToString(),
                    IsPublished = c.IsPublished,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category.Name,
                    InstructorId = c.InstructorId,
                    InstructorName = c.Instructor.FullName
                })
                .ToListAsync();

            var result = Result<IEnumerable<GetCourseDto>>.Ok(courses);
            cache.Set(AllCoursesCacheKey, result, TimeSpan.FromMinutes(10));

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all courses");
            return Result<IEnumerable<GetCourseDto>>.Fail("Error retrieving courses from database");
        }
    }

    public async Task<PagedResult<GetCourseDto>> GetFilteredAsync(CourseFilterDto filter)
    {
        try
        {
            var query = await courseRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(c => c.Title.ToLower().Contains(term) ||
                                         (c.Description != null && c.Description.ToLower().Contains(term)));
            }

            if (filter.CategoryId.HasValue)
                query = query.Where(c => c.CategoryId == filter.CategoryId.Value);

            if (filter.InstructorId.HasValue)
                query = query.Where(c => c.InstructorId == filter.InstructorId.Value);

            if (filter.Level.HasValue)
                query = query.Where(c => (int)c.Level == filter.Level.Value);

            if (filter.MinPrice.HasValue)
                query = query.Where(c => c.Price >= filter.MinPrice.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(c => c.Price <= filter.MaxPrice.Value);

            if (filter.IsPublished.HasValue)
                query = query.Where(c => c.IsPublished == filter.IsPublished.Value);

            var totalCount = await query.CountAsync();

            var courses = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(c => new GetCourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ThumbnailPath = c.ThumbnailPath,
                    Price = c.Price,
                    Level = c.Level.ToString(),
                    IsPublished = c.IsPublished,
                    CategoryId = c.CategoryId,
                    CategoryName = c.Category.Name,
                    InstructorId = c.InstructorId,
                    InstructorName = c.Instructor.FullName
                })
                .ToListAsync();

            return PagedResult<GetCourseDto>.Ok(courses, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync with filter: {@Filter}", filter);
            throw;
        }
    }

    public async Task<Result<GetCourseDto?>> GetByIdAsync(int id)
    {
        try
        {
            var course = await courseRepository.GetByIdAsync(id);
            if (course == null)
                return Result<GetCourseDto?>.Fail("Course not found");

            var dto = new GetCourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                ThumbnailPath = course.ThumbnailPath,
                Price = course.Price,
                Level = course.Level.ToString(),
                IsPublished = course.IsPublished,
                CategoryId = course.CategoryId,
                CategoryName = course.Category.Name,
                InstructorId = course.InstructorId,
                InstructorName = course.Instructor.FullName
            };

            return Result<GetCourseDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting course by id {Id}", id);
            return Result<GetCourseDto?>.Fail("Error retrieving course");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateCourseDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<string>.Fail("Title is required");

            if (string.IsNullOrWhiteSpace(dto.Description))
                return Result<string>.Fail("Description is required");

            if (dto.Level <= 0)
                return Result<string>.Fail("Level is required");

            if (dto.Price < 0)
                return Result<string>.Fail("Price must be non-negative");

            if (dto.CategoryId <= 0)
                return Result<string>.Fail("CategoryId is required");

            if (dto.InstructorId <= 0)
                return Result<string>.Fail("InstructorId is required");

            var course = new Course
            {
                Title = dto.Title,
                Description = dto.Description,
                Price = dto.Price,
                Level = (CourseLevel)dto.Level,
                CategoryId = dto.CategoryId,
                InstructorId = dto.InstructorId,
                IsPublished = false
            };

            await courseRepository.AddAsync(course);
            cache.Remove(AllCoursesCacheKey);

            return Result<string>.Ok("Course created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating course. DTO: {@Dto}", dto);
            return Result<string>.Fail("Error creating course");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateCourseDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<string>.Fail("Title is required");

            if (string.IsNullOrWhiteSpace(dto.Description))
                return Result<string>.Fail("Description is required");

            if (dto.Level <= 0)
                return Result<string>.Fail("Level is required");

            if (dto.Price < 0)
                return Result<string>.Fail("Price must be non-negative");

            if (dto.CategoryId <= 0)
                return Result<string>.Fail("CategoryId is required");

            var existing = await courseRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Course not found");

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Price = dto.Price;
            existing.Level = (CourseLevel)dto.Level;
            existing.CategoryId = dto.CategoryId;

            await courseRepository.UpdateAsync(existing);
            cache.Remove(AllCoursesCacheKey);

            return Result<string>.Ok("Course updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating course {Id}", id);
            return Result<string>.Fail("Error updating course");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await courseRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Course not found");

            await courseRepository.DeleteAsync(existing);
            cache.Remove(AllCoursesCacheKey);

            return Result<string>.Ok("Course deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting course {Id}", id);
            return Result<string>.Fail("Error deleting course");
        }
    }
}
