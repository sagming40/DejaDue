using System.Threading.RateLimiting;
using Microsoft.Extensions.Options;

namespace DejaDue.Api.RateLimits;

public sealed class MailThrottle : IDisposable  // 같은 주소로 가는 요청 메일 ─ 1분에 Limit통 · 하루 PerDay통 (0018)
{
    private readonly PartitionedRateLimiter<string> limiter;

    public MailThrottle(IOptions<RateLimitOptions> options)
    {
        var o = options.Value.Recipient;
        limiter = PartitionedRateLimiter.CreateChained(  // 둘 다 통과해야 보낸다
            PartitionedRateLimiter.Create<string, string>(to => RateLimitPartition.GetTokenBucketLimiter(to, _ =>
                new TokenBucketRateLimiterOptions { TokenLimit = o.Limit, TokensPerPeriod = 1, ReplenishmentPeriod = o.Every, QueueLimit = 0 })),
            PartitionedRateLimiter.Create<string, string>(to => RateLimitPartition.GetFixedWindowLimiter(to, _ =>
                new FixedWindowRateLimiterOptions { PermitLimit = o.PerDay, Window = TimeSpan.FromDays(1), QueueLimit = 0 })));
    }

    public bool Allow(string to)
    {
        using var lease = limiter.AttemptAcquire(to.Trim().ToUpperInvariant());  // Identity 정규화와 같게 ─ 대소문자만 다른 주소는 같은 칸
        return lease.IsAcquired;
    }

    public void Dispose() => limiter.Dispose();  // 칸 정리 타이머를 멈춘다
}
