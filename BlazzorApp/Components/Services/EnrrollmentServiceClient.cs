using System.Net.Http.Json;
using Application.DTOs.EnrollmentDto;
using Application.Results;
using BlazzorApp.Components.Interfaces;

namespace BlazzorApp.Components.Services;

public class EnrollmentServiceClient : IEnrollmentServiceClient
{
    private readonly HttpClient _httpClient;

    public EnrollmentServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Result<List<GetEnrollmentDto>>> GetMyEnrollmentsAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<Result<List<GetEnrollmentDto>>>("api/enrollments/my");
            return response ?? Result<List<GetEnrollmentDto>>.Fail("No data received from server.");
        }
        catch (Exception ex)
        {
            return Result<List<GetEnrollmentDto>>.Fail($"Error: {ex.Message}");
        }
    }

    public async Task<Result<string>> CreateEnrollmentAsync(CreateEnrollmentDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/enrollments", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Result<string>>() 
                       ?? Result<string>.Ok("Enrolled successfully.");
            }
            var error = await response.Content.ReadAsStringAsync();
            return Result<string>.Fail(error ?? "Failed to create enrollment.");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail($"Error: {ex.Message}");
        }
    }

    public async Task<Result<string>> UpdateProgressAsync(int id, UpdateEnrollmentDto dto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/enrollments/{id}/progress", dto);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Result<string>>() 
                       ?? Result<string>.Ok("Progress updated successfully.");
            }
            var error = await response.Content.ReadAsStringAsync();
            return Result<string>.Fail(error ?? "Failed to update progress.");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail($"Error: {ex.Message}");
        }
    }

    public async Task<Result<string>> DeleteEnrollmentAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/enrollments/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Result<string>>() 
                       ?? Result<string>.Ok("Enrollment deleted successfully.");
            }
            var error = await response.Content.ReadAsStringAsync();
            return Result<string>.Fail(error ?? "Failed to delete enrollment.");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail($"Error: {ex.Message}");
        }
    }
}