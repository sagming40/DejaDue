namespace DejaDue.Api.Mail;

public interface IMailSender // TEST에서 FAKE로 바꿔 끼울 자리
{
    Task SendAsync(OutgoingMail mail, CancellationToken ct);
}
