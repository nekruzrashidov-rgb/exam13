using Application.Common;
using Application.DTOs.CategoryDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class CategoryService(
    ICategoryRepository categoryRepository,
    IMemoryCache cache,
    ILogger<CategoryService> logger) : ICategoryService
{
    private const string AllCategoriesCacheKey = "categories_all";

    public async Task<Result<IEnumerable<GetCategoryDto>>> GetAllAsync()
    {
        try
        {
            if (cache.TryGetValue(AllCategoriesCacheKey, out Result<IEnumerable<GetCategoryDto>>? cached))
                return cached!;

            var query = await categoryRepository.GetAllAsync();

            var categories = await query
                .Select(c => new GetCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                })
                .ToListAsync();

            var result = Result<IEnumerable<GetCategoryDto>>.Ok(categories);
            cache.Set(AllCategoriesCacheKey, result, TimeSpan.FromMinutes(10));

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all categories");
            return Result<IEnumerable<GetCategoryDto>>.Fail("Error retrieving categories from database");
        }
    }

    public async Task<PagedResult<GetCategoryDto>> GetFilteredAsync(CategoryFilterDto filter)
    {
        try
        {
            var query = await categoryRepository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(c => c.Name.ToLower().Contains(term) ||
                                         (c.Description != null && c.Description.ToLower().Contains(term)));
            }

            var totalCount = await query.CountAsync();

            var categories = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(c => new GetCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                })
                .ToListAsync();

            return PagedResult<GetCategoryDto>.Ok(categories, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync for categories");
            throw;
        }
    }

    public async Task<Result<GetCategoryDto?>> GetByIdAsync(int id)
    {
        try
        {
            var category = await categoryRepository.GetByIdAsync(id);
            if (category == null)
                return Result<GetCategoryDto?>.Fail("Category not found");

            var dto = new GetCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
            };

            return Result<GetCategoryDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting category by id {Id}", id);
            return Result<GetCategoryDto?>.Fail("Error retrieving category");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateCategoryDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Result<string>.Fail("Name is required");

            if (string.IsNullOrWhiteSpace(dto.Description))
                return Result<string>.Fail("Description is required");

            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description,
            };

            await categoryRepository.AddAsync(category);
            cache.Remove(AllCategoriesCacheKey);

            return Result<string>.Ok("Category created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating category");
            return Result<string>.Fail("Error creating category");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return Result<string>.Fail("Name is required");

            if (string.IsNullOrWhiteSpace(dto.Description))
            {
                return Result<string>.Fail("Description is required");
            }


            var existing = await categoryRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Category not found");

            existing.Name = dto.Name;
            existing.Description = dto.Description;

            await categoryRepository.UpdateAsync(existing);
            cache.Remove(AllCategoriesCacheKey);

            return Result<string>.Ok("Category updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating category {Id}", id);
            return Result<string>.Fail("Error updating category");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await categoryRepository.GetByIdAsync(id);
            if (existing == null)
                return Result<string>.Fail("Category not found");

            await categoryRepository.DeleteAsync(existing);
            cache.Remove(AllCategoriesCacheKey);

            return Result<string>.Ok("Category deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting category {Id}", id);
            return Result<string>.Fail("Error deleting category");
        }
    }
}
