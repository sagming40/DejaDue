using System.Threading.Channels;

namespace DejaDue.Api.Mail;

public record OutgoingMail(string To, string Subject, string Body);

public class MailQueue // 요청은 넣기만, 보내는 건 MailSendingService
{
    private readonly Channel<OutgoingMail> channel = Channel.CreateUnbounded<OutgoingMail>();

    public void Enqueue(OutgoingMail mail) => channel.Writer.TryWrite(mail);  // Unbounded라 늘 true
    public ChannelReader<OutgoingMail> Reader => channel.Reader;
}
