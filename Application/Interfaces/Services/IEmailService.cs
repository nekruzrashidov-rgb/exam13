using Application.DTOs.Settings;

namespace Application.Interfaces.Services;

public interface IEmailService
{
    Task<bool> SendAsync(string toEmail, string subject, string messageBody);
}