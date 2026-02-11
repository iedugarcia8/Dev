namespace AlertasConvenios.Services;

public interface IEmailSender
{
    Task SendEmailAsync(string to, string subject, string bodyHtml);
}
