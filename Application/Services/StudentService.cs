using Application.Common;
using Application.DTOs.StudentDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class StudentService(
    IStudentRepository studentRepository,
    IMemoryCache cache,
    ILogger<StudentService> logger) : IStudentService
{
    private const string AllStudentsCacheKey = "students_all";

    public async Task<Result<IEnumerable<GetStudentDto>>> GetAllAsync()
    {
        try
        {
            if (cache.TryGetValue(AllStudentsCacheKey, out Result<IEnumerable<GetStudentDto>>? cached))
                return cached!;

            var query = await studentRepository.GetAllAsync();
            var students = await query
                .Select(s => new GetStudentDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    FullName = s.User.FullName,
                    Email = s.User.Email,
                    Bio = s.Bio,
                    ProfilePictureUrl = s.ProfilePictureUrl,
                    DateOfBirth = s.DateOfBirth
                })
                .ToListAsync();

            var result = Result<IEnumerable<GetStudentDto>>.Ok(students);
            cache.Set(AllStudentsCacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all students");
            return Result<IEnumerable<GetStudentDto>>.Fail("Error retrieving students from database");
        }
    }

    public async Task<PagedResult<GetStudentDto>> GetFilteredAsync(StudentFilterDto filter)
    {
        try
        {
            var query = await studentRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(s => s.User.FullName.ToLower().Contains(term) ||
                                         s.User.Email.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var students = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(s => new GetStudentDto
                {
                    Id = s.Id,
                    UserId = s.UserId,
                    FullName = s.User.FullName,
                    Email = s.User.Email,
                    Bio = s.Bio,
                    ProfilePictureUrl = s.ProfilePictureUrl,
                    DateOfBirth = s.DateOfBirth
                })
                .ToListAsync();

            return PagedResult<GetStudentDto>.Ok(students, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync for students");
            throw;
        }
    }

    public async Task<Result<GetStudentDto?>> GetByIdAsync(int id)
    {
        try
        {
            var student = await studentRepository.GetByIdAsync(id);
            if (student == null)
                return Result<GetStudentDto?>.Fail("Student not found");

            var dto = new GetStudentDto
            {
                Id = student.Id,
                UserId = student.UserId,
                FullName = student.User.FullName,
                Email = student.User.Email,
                Bio = student.Bio,
                ProfilePictureUrl = student.ProfilePictureUrl,
                DateOfBirth = student.DateOfBirth
            };

            return Result<GetStudentDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting student by id {Id}", id);
            return Result<GetStudentDto?>.Fail("Error retrieving student");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateStudentDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Bio))
                return Result<string>.Fail("Bio is required");

            if (dto.DateOfBirth == DateTime.MinValue)
                return Result<string>.Fail("Date of birth is required");

            if (string.IsNullOrWhiteSpace(dto.ProfilePictureUrl))
                return Result<string>.Fail("Profile picture is required");

            var student = new Student
            {
                UserId = dto.UserId,
                Bio = dto.Bio,
                ProfilePictureUrl = dto.ProfilePictureUrl,
                DateOfBirth = dto.DateOfBirth
            };

            await studentRepository.AddAsync(student);
            cache.Remove(AllStudentsCacheKey);

            return Result<string>.Ok("Student created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating student. DTO: {@Dto}", dto);
            return Result<string>.Fail("Error creating student");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateStudentDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Bio))
                return Result<string>.Fail("Bio is required");

            if (dto.DateOfBirth == DateTime.MinValue)
                return Result<string>.Fail("Date of birth is required");

            if (string.IsNullOrWhiteSpace(dto.ProfilePictureUrl))
                return Result<string>.Fail("Profile picture is required");

            var existing = await studentRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Student not found");

            existing.Bio = dto.Bio;
            existing.ProfilePictureUrl = dto.ProfilePictureUrl;
            existing.DateOfBirth = dto.DateOfBirth;

            await studentRepository.UpdateAsync(existing);
            cache.Remove(AllStudentsCacheKey);

            return Result<string>.Ok("Student updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating student {Id}", id);
            return Result<string>.Fail("Error updating student");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await studentRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Student not found");

            await studentRepository.DeleteAsync(existing);
            cache.Remove(AllStudentsCacheKey);

            return Result<string>.Ok("Student deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting student {Id}", id);
            return Result<string>.Fail("Error deleting student");
        }
    }
}
