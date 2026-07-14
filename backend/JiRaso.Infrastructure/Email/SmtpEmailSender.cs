using JiRaso.Application.Abstractions;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace JiRaso.Infrastructure.Email;

public class SmtpEmailSender(
    IOptions<SmtpOptions> options,
    IHostEnvironment environment,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly SmtpOptions _options = options.Value;

    public Task SendVerificationEmailAsync(
        string toEmail,
        string verificationLink,
        CancellationToken cancellationToken = default) =>
        SendEmailWithLinkAsync(
            toEmail,
            subject: "JiRaso - Verify your email address",
            textBody:
                "Welcome to JiRaso!\n\n" +
                "Please verify your email address by opening the link below:\n\n" +
                $"{verificationLink}\n\n" +
                "The link expires in 24 hours. If you did not create an account, ignore this email.",
            htmlBody:
                "<p>Welcome to JiRaso!</p>" +
                $"<p>Please verify your email address by clicking <a href=\"{verificationLink}\">this link</a>.</p>" +
                "<p>The link expires in 24 hours. If you did not create an account, ignore this email.</p>",
            emailKind: "Verification",
            link: verificationLink,
            cancellationToken);

    public Task SendPasswordResetEmailAsync(
        string toEmail,
        string resetLink,
        CancellationToken cancellationToken = default) =>
        SendEmailWithLinkAsync(
            toEmail,
            subject: "JiRaso - Reset your password",
            textBody:
                "A password reset was requested for your JiRaso account.\n\n" +
                "Open the link below to choose a new password:\n\n" +
                $"{resetLink}\n\n" +
                "The link expires in 1 hour. If you did not request a password reset, ignore this email.",
            htmlBody:
                "<p>A password reset was requested for your JiRaso account.</p>" +
                $"<p>Click <a href=\"{resetLink}\">this link</a> to choose a new password.</p>" +
                "<p>The link expires in 1 hour. If you did not request a password reset, ignore this email.</p>",
            emailKind: "Password reset",
            link: resetLink,
            cancellationToken);

    private async Task SendEmailWithLinkAsync(
        string toEmail,
        string subject,
        string textBody,
        string htmlBody,
        string emailKind,
        string link,
        CancellationToken cancellationToken)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_options.From));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = subject;
        message.Body = new BodyBuilder
        {
            TextBody = textBody,
            HtmlBody = htmlBody
        }.ToMessageBody();

        try
        {
            using var client = new SmtpClient();
            var socketOptions = _options.EnableSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.Auto;

            await client.ConnectAsync(_options.Host, _options.Port, socketOptions, cancellationToken);

            if (!string.IsNullOrEmpty(_options.Username))
            {
                await client.AuthenticateAsync(_options.Username, _options.Password ?? string.Empty, cancellationToken);
            }

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            logger.LogInformation("{EmailKind} email sent to {Email}.", emailKind, toEmail);

            if (environment.IsDevelopment())
            {
                logger.LogInformation("{EmailKind} link for {Email}: {Link}", emailKind, toEmail, link);
            }
        }
        catch (Exception ex)
        {
            // Email delivery must never break the auth flow; the link is logged so the
            // flow stays testable without a reachable SMTP server.
            logger.LogWarning(ex, "SMTP unavailable; {EmailKind} link for {Email}: {Link}",
                emailKind, toEmail, link);
        }
    }
}
