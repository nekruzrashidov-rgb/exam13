using Application.DTOs.LessonDto;
using Application.Results;
using System.Net.Http.Json;
using BlazzorApp.Components.Interfaces;

namespace BlazzorApp.Components.Services;

public class LessonServiceClient : ILessonServiceClient
{
    private readonly HttpClient _httpClient;

    public LessonServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // 🔹 Гирифтани дарсҳо аз рӯи CourseId
    public async Task<Result<List<GetLessonDto>>> GetLessonsByCourseIdAsync(int courseId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<Result<List<GetLessonDto>>>($"api/courses/{courseId}/lessons");
            return response ?? Result<List<GetLessonDto>>.Fail("No response from server.");
        }
        catch (Exception ex)
        {
            return Result<List<GetLessonDto>>.Fail($"Error: {ex.Message}");
        }
    }

    // 🔹 Сохтани дарс дар дохили курси муайян
    public async Task<Result<string>> CreateLessonAsync(int courseId, CreateLessonDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync($"api/courses/{courseId}/lessons", dto);
            
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<Result<string>>();
                return result ?? Result<string>.Ok("Lesson created successfully");
            }
            
            var error = await response.Content.ReadAsStringAsync();
            return Result<string>.Fail(error ?? "Unexpected error occurred.");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail($"Error: {ex.Message}");
        }
    }

    // 🔹 Янги кардани дарс
    public async Task<Result<string>> UpdateLessonAsync(int courseId, int id, UpdateLessonDto dto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/courses/{courseId}/lessons/{id}", dto);
            
            if (response.IsSuccessStatusCode)
            {
                return Result<string>.Ok
                    ("Lesson updated successfully");
            }
            
            var error = await response.Content.ReadAsStringAsync();
            return Result<string>.Fail(error ?? "Unexpected error occurred.");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail($"Error: {ex.Message}");
        }
    }

    // 🔹 Нест кардани дарс
    public async Task<Result<string>> DeleteLessonAsync(int courseId, int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/courses/{courseId}/lessons/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                return Result<string>.Ok("Lesson deleted successfully");
            }
            
            var error = await response.Content.ReadAsStringAsync();
            return Result<string>.Fail(error ?? "Unexpected error occurred.");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail($"Error: {ex.Message}");
        }
    }
}