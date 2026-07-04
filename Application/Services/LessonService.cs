using Application.Common;
using Application.DTOs.LessonDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class LessonService(
    ILessonRepository lessonRepository,
    ILogger<LessonService> logger) : ILessonService
{
    public async Task<Result<IEnumerable<GetLessonDto>>> GetAllAsync()
    {
        try
        {
            var query = await lessonRepository.GetAllAsync();
            var lessons = await query
                .Select(l => new GetLessonDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    Description = l.Description,
                    VideoUrl = l.VideoUrl,
                    Content = l.Content,
                    Order = l.Order,
                    DurationMinutes = l.DurationMinutes
                })
                .ToListAsync();

            return Result<IEnumerable<GetLessonDto>>.Ok(lessons);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all lessons");
            return Result<IEnumerable<GetLessonDto>>.Fail("Error retrieving lessons from database");
        }
    }

    public async Task<PagedResult<GetLessonDto>> GetFilteredAsync(LessonFilterDto filter)
    {
        try
        {
            var query = await lessonRepository.GetAllAsync();

            if (filter.CourseId > 0)
                query = query.Where(l => l.CourseId == filter.CourseId);

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(l => l.Title.ToLower().Contains(term) ||
                                         (l.Description != null && l.Description.ToLower().Contains(term)));
            }

            var totalCount = await query.CountAsync(); // Сараввал ҳисоб мекунад

            var lessons = await query
                .OrderBy(l => l.Order) // Иловатан: тартиб додани дарсҳо
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(l => new GetLessonDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    Description = l.Description,
                    VideoUrl = l.VideoUrl,
                    Content = l.Content,
                    Order = l.Order,
                    DurationMinutes = l.DurationMinutes
                })
                .ToListAsync(); // Баъд маълумотро мегирад (Ҳамааш пайдарпай)

            return PagedResult<GetLessonDto>.Ok(lessons, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync for lessons");
            throw;
        }
    }

    public async Task<Result<GetLessonDto?>> GetByIdAsync(int id)
    {
        try
        {
            var lesson = await lessonRepository.GetByIdAsync(id);
            if (lesson == null)
                return Result<GetLessonDto?>.Fail("Lesson not found");

            var dto = new GetLessonDto
            {
                Id = lesson.Id,
                Title = lesson.Title,
                Description = lesson.Description,
                VideoUrl = lesson.VideoUrl,
                Content = lesson.Content,
                Order = lesson.Order,
                DurationMinutes = lesson.DurationMinutes
            };

            return Result<GetLessonDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting lesson by id {Id}", id);
            return Result<GetLessonDto?>.Fail("Error retrieving lesson");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateLessonDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Title)) return Result<string>.Fail("Title is required");
            if (string.IsNullOrWhiteSpace(dto.Description)) return Result<string>.Fail("Description is required");

            var lesson = new Lesson
            {
                Title = dto.Title,
                Description = dto.Description,
                VideoUrl = dto.VideoUrl,
                Content = dto.Content,
                Order = dto.Order,
                DurationMinutes = dto.DurationMinutes,
                CourseId = dto.CourseId
            };

            await lessonRepository.AddAsync(lesson);
            return Result<string>.Ok("Lesson created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating lesson");
            return Result<string>.Fail("Error creating lesson");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateLessonDto dto)
    {
        try
        {
            var existing = await lessonRepository.GetByIdAsync(id);
            if (existing == null) return Result<string>.Fail("Lesson not found");

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.VideoUrl = dto.VideoUrl;
            existing.Content = dto.Content;
            existing.Order = dto.Order;
            existing.DurationMinutes = dto.DurationMinutes;

            await lessonRepository.UpdateAsync(existing);
            return Result<string>.Ok("Lesson updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating lesson {Id}", id);
            return Result<string>.Fail("Error updating lesson");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await lessonRepository.GetByIdAsync(id);
            if (existing == null) return Result<string>.Fail("Lesson not found");

            await lessonRepository.DeleteAsync(existing);
            return Result<string>.Ok("Lesson deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting lesson {Id}", id);
            return Result<string>.Fail("Error deleting lesson");
        }
    }
}