using Application.DTOs.UserDto;
using Application.DTOs.PasswordsDto;
using Application.Results;
using BlazzorApp.Components.Interfaces;
using System.Net.Http.Json;

namespace BlazzorApp.Components.Services;

public class AuthServiceClient(HttpClient httpClient) : IAuthServiceClient
{
    public async Task<Result<UserInfoDto>> LoginAsync(LoginDto dto)
    {
        try
        {
            // 1. Тоза кардани Enter ва пробелҳои пинҳонӣ
            if (dto != null)
            {
                dto.Email = dto.Email?.Trim().Replace("\r", "").Replace("\n", "");
                dto.Password = dto.Password?.Trim().Replace("\r", "").Replace("\n", "");
            }

            // 2. Фиристодани запрос ба Web API
            var response = await httpClient.PostAsJsonAsync("api/auth/login", dto);
        
            // 3. Агар ҳама чиз зуд ва муваффақ бошад
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<Result<UserInfoDto>>();
                return data ?? Result<UserInfoDto>.Fail("Unknown error occurred while parsing profile data.");
            }

            // 4. Агар хатогӣ шавад, матни оддиро мехонем то краш нашавад
            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<UserInfoDto>.Fail(!string.IsNullOrWhiteSpace(errorContent) ? errorContent : $"Login failed: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<UserInfoDto>.Fail($"Connection error: {ex.Message}");
        }
    }

    public async Task<Result<string>> RegisterAsync(RegisterDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/register", dto);
        var data = await response.Content.ReadFromJsonAsync<Result<string>>();
        return data ?? Result<string>.Fail("Хатогии рӯйхатгирӣ");
    }

    public async Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        try
        {
            // Фиристодани запрос ба Web API
            var response = await httpClient.PostAsJsonAsync("api/auth/forgot-password", dto);
        
            if (response.IsSuccessStatusCode)
            {
                var data = await response.Content.ReadFromJsonAsync<Result<string>>();
                return data ?? Result<string>.Fail("Unknown system error.");
            }

            // Агар сервер хатогӣ диҳад, матни оддиро мехонем (то краш нашавад)
            var errorContent = await response.Content.ReadAsStringAsync();
            return Result<string>.Fail(!string.IsNullOrWhiteSpace(errorContent) ? errorContent : $"Server error: {response.StatusCode}");
        }
        catch (Exception ex)
        {
            return Result<string>.Fail($"Connection failed: {ex.Message}");
        }
    }

    public async Task<Result<bool>> VerifyCodeAsync(VerifyCodeDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/verify-code", dto);
        var data = await response.Content.ReadFromJsonAsync<Result<bool>>();
        return data ?? Result<bool>.Fail("Код нодуруст аст");
    }

    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/reset-password", dto);
        var data = await response.Content.ReadFromJsonAsync<Result<string>>();
        return data ?? Result<string>.Fail("Хатогӣ дар навсозии парол");
    }

    public async Task<Result<string>> ChangePasswordAsync(int id, ChangePasswordDto dto)
    {
        var response = await httpClient.PostAsJsonAsync($"api/auth/change-password/{id}", dto);
        var data = await response.Content.ReadFromJsonAsync<Result<string>>();
        return data ?? Result<string>.Fail("Хатогӣ дар тағйири парол");
    }
}