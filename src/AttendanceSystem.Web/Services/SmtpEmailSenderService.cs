using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AttendanceSystem.Web.Services;

public interface IEmailSenderService
{
    Task<bool> SendNewUserPasswordEmailAsync(ApplicationUser user, string temporaryPassword, CancellationToken ct = default);
}

public class SmtpEmailSenderService(
    IOptions<SmtpOptions> smtpOptions,
    ApplicationDbContext db,
    ILogger<SmtpEmailSenderService> logger) : IEmailSenderService
{
    private readonly SmtpOptions _options = smtpOptions.Value;

    public async Task<bool> SendNewUserPasswordEmailAsync(ApplicationUser user, string temporaryPassword, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new InvalidOperationException("使用者缺少 Email，無法寄送密碼通知信");
        }

        var log = new EmailNotificationLog
        {
            UserId = user.Id,
            Type = EmailNotificationType.NewUserPassword,
            SentAt = DateTimeOffset.UtcNow,
        };

        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
            message.To.Add(new MailboxAddress(user.FullName, user.Email));
            message.Subject = "您的出缺勤管理系統帳號已建立";
            message.Body = new TextPart("plain")
            {
                Text = $"""
                    {user.FullName} 您好，

                    您的出缺勤管理系統帳號已建立完成：
                    登入帳號：{user.Email}
                    初始密碼：{temporaryPassword}

                    請盡快登入系統並修改密碼。
                    """
            };

            using var client = new SmtpClient();
            await client.ConnectAsync(_options.Host, _options.Port, _options.EnableSsl, ct);
            if (!string.IsNullOrEmpty(_options.Username))
            {
                await client.AuthenticateAsync(_options.Username, _options.Password, ct);
            }
            await client.SendAsync(message, ct);
            await client.DisconnectAsync(true, ct);

            log.Status = EmailNotificationStatus.Sent;
            db.EmailNotificationLogs.Add(log);
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "寄送新使用者密碼通知信失敗：{Email}", user.Email);
            log.Status = EmailNotificationStatus.Failed;
            log.ErrorMessage = ex.Message;
            db.EmailNotificationLogs.Add(log);
            await db.SaveChangesAsync(ct);
            return false;
        }
    }
}
