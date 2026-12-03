using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace DejaDue.Api.Mail;

public class SmtpMailSender(IOptions<MailOptions> options) : IMailSender
{
    public async Task SendAsync(OutgoingMail mail, CancellationToken ct)
    {
        var o = options.Value;
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(o.FromName, o.FromAddress));
        message.To.Add(MailboxAddress.Parse(mail.To));
        message.Subject = mail.Subject;
        message.Body = new TextPart("plain") { Text = mail.Body };

        using var client = new SmtpClient();  // 한 통마다 연결 ─ 상태가 없어 Singleton이어도 안전
        await client.ConnectAsync(o.Host, o.Port, SecureSocketOptions.None, ct);  // TLS · 인증은 M5
        await client.SendAsync(message, ct);
        await client.DisconnectAsync(true, ct);
    }
}
