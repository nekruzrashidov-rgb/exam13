using Application.Common;
using Application.DTOs.UserDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class UserService(
    IUserRepository userRepository,
    IMemoryCache cache,
    ILogger<UserService> logger) : IUserService
{
    private const string AllUsersCacheKey = "users_all";

    public async Task<Result<IEnumerable<GetUserDto>>> GetAllAsync()
    {
        try
        {
            if (cache.TryGetValue(AllUsersCacheKey, out Result<IEnumerable<GetUserDto>>? cached))
                return cached!;

            var query = await userRepository.GetAllAsync();
            var users = await query
                .Select(u => new GetUserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            var result = Result<IEnumerable<GetUserDto>>.Ok(users);
            cache.Set(AllUsersCacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all users");
            return Result<IEnumerable<GetUserDto>>.Fail("Error retrieving users from database");
        }
    }

    public async Task<PagedResult<GetUserDto>> GetFilteredAsync(UserFilterDto filter)
    {
        try
        {
            var query = await userRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(u => u.FullName.ToLower().Contains(term) || u.Email.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(filter.Role))
                query = query.Where(u => u.Role == filter.Role);

            if (filter.IsActive.HasValue)
                query = query.Where(u => u.IsActive == filter.IsActive.Value);

            var totalCount = await query.CountAsync();

            var users = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(u => new GetUserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return PagedResult<GetUserDto>.Ok(users, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync for users");
            throw;
        }
    }

    public async Task<Result<GetUserDto?>> GetByIdAsync(int id)
    {
        try
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user == null)
                return Result<GetUserDto?>.Fail("User not found");

            var dto = new GetUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive
            };

            return Result<GetUserDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting user by id {Id}", id);
            return Result<GetUserDto?>.Fail("Error retrieving user");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateUserDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
                return Result<string>.Fail("Email is required");

            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Result<string>.Fail("FullName is required");

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result<string>.Fail("PhoneNumber is required");

            if (string.IsNullOrWhiteSpace(dto.Role))
                return Result<string>.Fail("Role is required");

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
                return Result<string>.Fail("Password must be at least 6 characters");

            var existing = await userRepository.GetByEmailAsync(dto.Email);
            if (existing != null)
                return Result<string>.Fail("User with this email already exists");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role,
                PhoneNumber = dto.PhoneNumber,
                IsActive = true
            };

            await userRepository.AddAsync(user);
            cache.Remove(AllUsersCacheKey);

            return Result<string>.Ok("User created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating user. DTO: {@Dto}", dto);
            return Result<string>.Fail("Error creating user");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateUserDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Result<string>.Fail("FullName is required");

            if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
                return Result<string>.Fail("PhoneNumber is required");

            var existing = await userRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("User not found");

            existing.FullName = dto.FullName;
            existing.PhoneNumber = dto.PhoneNumber;
            existing.IsActive = dto.IsActive;

            await userRepository.UpdateAsync(existing);
            cache.Remove(AllUsersCacheKey);

            return Result<string>.Ok("User updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating user {Id}", id);
            return Result<string>.Fail("Error updating user");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await userRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("User not found");

            await userRepository.DeleteAsync(existing);
            cache.Remove(AllUsersCacheKey);

            return Result<string>.Ok("User deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting user {Id}", id);
            return Result<string>.Fail("Error deleting user");
        }
    }
}
