using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace JwtWithIdentity.Helpers;

public sealed class SmtpEmailHelper : IEmailHelper
{
    private readonly EmailSettings _settings;

    public SmtpEmailHelper(IOptions<EmailSettings> options)
    {
        _settings = options.Value;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken ct = default)
    {
        using var smtp = new SmtpClient(_settings.Host, _settings.Port)
        {
            Credentials = new NetworkCredential(_settings.Username, _settings.Password),
            EnableSsl = _settings.EnableSsl,
        };

        using var mail = new MailMessage
        {
            From = new MailAddress(_settings.FromEmail, _settings.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        mail.To.Add(toEmail);

        // SmtpClient-in async metodu CancellationToken qebul etmir.
        // Amma yenede async olaraq gonderirik.
        await smtp.SendMailAsync(mail);
    }
}
