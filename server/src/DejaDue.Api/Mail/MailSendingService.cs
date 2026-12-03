namespace DejaDue.Api.Mail;

public class MailSendingService(MailQueue queue, IMailSender sender, ILogger<MailSendingService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var mail in queue.Reader.ReadAllAsync(stoppingToken))  // 줄이 빌 때는 기다린다
        {
            try
            {
                await sender.SendAsync(mail, stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)  // 꺼질 때의 취소는 그대로 내보낸다
            {
                logger.LogWarning(ex, "메일 보내기 실패: {Subject}", mail.Subject);
            }
        }
    }
}
