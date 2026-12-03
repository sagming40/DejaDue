namespace DejaDue.Api.Mail;

public class MailOptions // appsettings "Mail" 절
{
    public string Host { get; set; } = "";
    public int Port { get; set; }
    public string FromAddress { get; set; } = "";
    public string FromName { get; set; } = "DejaDue";
}
