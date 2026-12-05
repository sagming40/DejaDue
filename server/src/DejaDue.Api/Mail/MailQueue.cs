using System.Threading.Channels;
using DejaDue.Api.RateLimits;

namespace DejaDue.Api.Mail;

public record OutgoingMail(string To, string Subject, string Body);

public class MailQueue(MailThrottle throttle, ILogger<MailQueue> logger) // 요청은 넣기만, 보내는 건 MailSendingService
{
    private readonly Channel<OutgoingMail> channel = Channel.CreateUnbounded<OutgoingMail>();

    public void Enqueue(OutgoingMail mail) => channel.Writer.TryWrite(mail);  // 보안 안내 ─ 언제나 보낸다. Unbounded라 늘 true

    // 요청으로 나가는 메일(확인 · 찾기 · 새 주소 확인) ─ 같은 주소로 잦으면 조용히 버린다. 응답은 그대로 202 (0018)
    public void EnqueueRequested(OutgoingMail mail)
    {
        if (throttle.Allow(mail.To)) Enqueue(mail);
        else logger.LogInformation("받는 주소 제한으로 메일을 보내지 않음: {Subject}", mail.Subject);  // 주소는 남기지 않는다
    }

    public ChannelReader<OutgoingMail> Reader => channel.Reader;
}
