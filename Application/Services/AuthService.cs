using Application.DTOs.UserDto;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Common;
using Application.DTOs.PasswordsDto;
using Application.DTOs.Settings;
using Application.Interfaces.Repository;

namespace Application.Services;

public class AuthService(
    IUserRepository userRepository,
    IOptions<JwtSettings> jwtSettings,
    IJwtTokenService jwtTokenService,
    IEmailService emailService,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public async Task<Result<string>> RegisterAsync(RegisterDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Result<string>.Fail("FullName is required");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return Result<string>.Fail("Email is required");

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
                Role = dto.Role ?? "Student",
                IsActive = true
            };

            await userRepository.AddAsync(user);

            return Result<string>.Ok("Registered successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during registration");
            return Result<string>.Fail("Registration failed");
        }
    }

    public async Task<Result<UserInfoDto>> LoginAsync(LoginDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                return Result<UserInfoDto>.Fail("Invalid email or password");

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isPasswordValid)
                return Result<UserInfoDto>.Fail("Invalid email or password");

            if (!user.IsActive)
                return Result<UserInfoDto>.Fail("Account is deactivated");

            var token = jwtTokenService.GenerateTokenAsync(user);

            return Result<UserInfoDto>.Ok(new UserInfoDto
            {
                AccessToken = token,
                User = new GetUserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = user.Role
                }
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during login");
            return Result<UserInfoDto>.Fail("Login failed");
        }
    }

    public async Task<Result<string>> ChangePasswordAsync(int id, ChangePasswordDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
                return Result<string>.Fail("New password must be at least 6 characters");

            if (string.IsNullOrWhiteSpace(dto.CurrentPassword))
                return Result<string>.Fail("Current password is required");

            var user = await userRepository.GetByIdAsync(id);
            if (user == null)
                return Result<string>.Fail("User not found");

            bool isCurrentValid = BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash);
            if (!isCurrentValid)
                return Result<string>.Fail("Current password is incorrect");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await userRepository.UpdateAsync(user);

            return Result<string>.Ok("Password changed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error changing password");
            return Result<string>.Fail("Error changing password");
        }
    }

    public async Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                return Result<string>.Fail("User not found");

            
            var resetCode = new Random().Next(100000, 999999).ToString();


            string messageBody = $"Your password reset code is: {resetCode}";

            user.ResetCode = resetCode;
            user.ResetCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);

            await userRepository.UpdateAsync(user);

            
            await emailService.SendAsync(user.Email, "Reset Password Code", messageBody);

            return Result<string>.Ok("Reset code sent to email");
        }
        catch (Exception ex)
        {
            var mailError = ex.InnerException is null
                ? ex.Message
                : $"{ex.Message} | Inner: {ex.InnerException.Message}";

            Console.WriteLine($"!!! [SMTP/EMAIL CRITICAL ERROR]: {mailError}");
            logger.LogError(ex, "Error occurred during forgot password execution.");

            return Result<string>.Fail($"Server Mail Error: {mailError}", ErrorType.InternalServerError);
        }
    }

    public async Task<Result<bool>> VerifyCodeAsync(VerifyCodeDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                return Result<bool>.Fail("User not found");

            if (user.ResetCode != dto.Code)
                return Result<bool>.Fail("Invalid code");

            if (user.ResetCodeExpiresAt < DateTime.UtcNow)
                return Result<bool>.Fail("Code expired");

            return Result<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in VerifyCode");
            return Result<bool>.Fail("Error verifying code");
        }
    }

    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                return Result<string>.Fail("User not found");

            if (user.ResetCode != dto.Code)
                return Result<string>.Fail("Invalid code");

            if (user.ResetCodeExpiresAt < DateTime.UtcNow)
                return Result<string>.Fail("Code expired");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.ResetCode = null!;
            user.ResetCodeExpiresAt = DateTime.MinValue;

            await userRepository.UpdateAsync(user);

            return Result<string>.Ok("Password reset successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in ResetPassword");
            return Result<string>.Fail("Error resetting password");
        }
    }
}
