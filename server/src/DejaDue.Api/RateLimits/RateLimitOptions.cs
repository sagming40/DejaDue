namespace DejaDue.Api.RateLimits;

public class RateLimitOptions  // appsettings "RateLimits" 절 ─ 테스트가 수치를 바꿔 끼운다 (0018)
{
    public BucketOptions AuthMail { get; set; } = new();
    public BucketOptions AuthTry { get; set; } = new();
    public BucketOptions Account { get; set; } = new();
    public RecipientOptions Recipient { get; set; } = new();
}

public class BucketOptions  // 토큰 버킷 하나 ─ Limit번까지 바로, 그 뒤 Every마다 1번씩 채움
{
    public int Limit { get; set; }
    public TimeSpan Every { get; set; }  // 설정에는 "00:05:00" 꼴
}

public class RecipientOptions : BucketOptions  // 받는 주소 ─ 버킷(Limit · Every)에 하루 상한을 더한다
{
    public int PerDay { get; set; }
}
