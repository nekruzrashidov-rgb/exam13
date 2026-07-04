using Application.DTOs.Settings;
using Application.Interfaces.Services;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;

namespace Infrastructure.Persistense.Services;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;

    public EmailService(IOptions<EmailSettings> emailSettings)
    {
        _emailSettings = emailSettings.Value;
    }

    public async Task<bool> SendAsync(string toEmail, string subject, string messageBody)
    {
        ValidateSettings(toEmail);

        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress("EduAdmin", _emailSettings.Email));
        emailMessage.To.Add(new MailboxAddress("", toEmail));
        emailMessage.Subject = subject;

        var bodyBuilder = new BodyBuilder { HtmlBody = messageBody };
        emailMessage.Body = bodyBuilder.ToMessageBody();

        using var client = new SmtpClient();
        try
        {
            var socketOptions = _emailSettings.Port == 465
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            await client.ConnectAsync(_emailSettings.SmtpServer, _emailSettings.Port, socketOptions);
            await client.AuthenticateAsync(_emailSettings.Email, _emailSettings.Password);
            await client.SendAsync(emailMessage);
            await client.DisconnectAsync(true);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"!!! [MailKit Error]: {ex.Message}");
            throw;
        }
    }

    private void ValidateSettings(string toEmail)
    {
        if (string.IsNullOrWhiteSpace(_emailSettings.SmtpServer))
            throw new InvalidOperationException("EmailSettings:SmtpServer is missing.");

        if (_emailSettings.Port <= 0)
            throw new InvalidOperationException("EmailSettings:Port is missing or invalid.");

        if (string.IsNullOrWhiteSpace(_emailSettings.Email))
            throw new InvalidOperationException("EmailSettings:Email is missing.");

        if (string.IsNullOrWhiteSpace(_emailSettings.Password))
            throw new InvalidOperationException("EmailSettings:Password is missing.");

        if (string.IsNullOrWhiteSpace(toEmail))
            throw new InvalidOperationException("Recipient email is missing.");
    }
}
