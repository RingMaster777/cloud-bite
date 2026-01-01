using System.Net;
using System.Net.Mail;

namespace CloudBite.Services;

public class EmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendWelcomeEmailAsync(string toEmail, string tenantName, string subdomain)
    {
        try
        {
            var subject = $"Welcome to CloudBite - {tenantName}";
            var body = $@"
                <h2>Welcome to CloudBite!</h2>
                <p>Your restaurant '{tenantName}' has been successfully registered.</p>
                <p>Your subdomain: <strong>{subdomain}.cloudbite.com</strong></p>
                <p>You have 14 days of free trial. Enjoy!</p>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send welcome email to {Email}", toEmail);
        }
    }

    public async Task SendPasswordResetEmailAsync(string toEmail, string resetToken)
    {
        try
        {
            var subject = "Password Reset - CloudBite";
            var body = $@"
                <h2>Password Reset Request</h2>
                <p>Click the link below to reset your password:</p>
                <p><a href='https://cloudbite.com/reset-password?token={resetToken}'>Reset Password</a></p>
                <p>This link expires in 1 hour.</p>
            ";

            await SendEmailAsync(toEmail, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send password reset email to {Email}", toEmail);
        }
    }

    private async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        var smtpServer = _configuration["Email:SmtpServer"];
        var smtpPort = int.Parse(_configuration["Email:SmtpPort"]!);
        var senderEmail = _configuration["Email:SenderEmail"];
        var senderName = _configuration["Email:SenderName"];
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];

        using var message = new MailMessage
        {
            From = new MailAddress(senderEmail!, senderName),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };
        message.To.Add(toEmail);

        using var client = new SmtpClient(smtpServer, smtpPort)
        {
            Credentials = new NetworkCredential(username, password),
            EnableSsl = true
        };

        await client.SendMailAsync(message);
        _logger.LogInformation("Email sent to {Email} with subject '{Subject}'", toEmail, subject);
    }
}
