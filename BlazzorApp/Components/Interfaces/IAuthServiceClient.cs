using Application.DTOs.PasswordsDto;
using Application.Results;

namespace BlazzorApp.Components.Interfaces;

public interface IAuthServiceClient
{
    Task<Result<UserInfoDto>> LoginAsync(LoginDto dto);
    Task<Result<string>> RegisterAsync(RegisterDto dto);
    Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<Result<bool>> VerifyCodeAsync(VerifyCodeDto dto);
    Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<Result<string>> ChangePasswordAsync(int id, ChangePasswordDto dto);
}