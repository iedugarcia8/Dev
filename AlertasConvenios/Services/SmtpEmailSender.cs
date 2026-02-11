using AlertasConvenios.Models;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace AlertasConvenios.Services;

public class SmtpEmailSender(IOptions<EmailSettings> emailOptions) : IEmailSender
{
    private readonly EmailSettings _settings = emailOptions.Value;

    public async Task SendEmailAsync(string to, string subject, string bodyHtml)
    {
        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            Credentials = new NetworkCredential(_settings.UserName, _settings.Password),
            EnableSsl = _settings.EnableSsl
        };

        using var message = new MailMessage(_settings.From, to)
        {
            Subject = subject,
            Body = bodyHtml,
            IsBodyHtml = true
        };

        await client.SendMailAsync(message);
    }
}
