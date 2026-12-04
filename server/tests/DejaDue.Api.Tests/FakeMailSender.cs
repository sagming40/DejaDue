using System.Collections.Concurrent;
using DejaDue.Api.Mail;

namespace DejaDue.Api.Tests;

public sealed class FakeMailSender : IMailSender  // SMTP 대신 보낸 메일을 모아 둔다
{
    private readonly ConcurrentQueue<OutgoingMail> _sent = new();  // 발송기(백그라운드)와 TEST가 동시에 만진다

    public Task SendAsync(OutgoingMail mail, CancellationToken ct)
    {
        _sent.Enqueue(mail);
        return Task.CompletedTask;
    }

    // 발송은 대기 줄을 거쳐 조금 늦게 일어나서 올 때까지 기다린다
    public async Task<OutgoingMail> WaitForAsync(string to, string subject, CancellationToken ct, int nth = 1)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            while (true)
            {
                var mail = _sent.Where(m => m.To == to && m.Subject == subject).Skip(nth - 1).FirstOrDefault();
                if (mail is not null) return mail;
                await Task.Delay(20, timeout.Token);
            }
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)  // TEST 취소가 아닌 5초 초과
        {
            throw new TimeoutException($"{to}에 '{subject}' 메일이 5초 안에 오지 않았다.");
        }
    }

    public int Count(string to, string subject) => _sent.Count(m => m.To == to && m.Subject == subject);
}
