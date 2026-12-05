using System.Net;
using System.Net.Sockets;                 // AddressFamily
using System.Security.Claims;
using System.Threading.RateLimiting;      // 토큰 버킷 · RateLimitPartition
using Microsoft.AspNetCore.RateLimiting;  // AddRateLimiter · OnRejectedContext
using Microsoft.Extensions.Options;

namespace DejaDue.Api.RateLimits;

public static class RateLimitPolicies  // 정책 이름 · 칸 나누기 · 429 응답 (0018)
{
    public const string AuthMail = "auth-mail";  // 메일이 나가는 열린 요청 ─ IP
    public const string AuthTry = "auth-try";    // 맞혀 볼 수 있는 열린 요청 ─ IP
    public const string Account = "account";     // LOGIN한 사용자의 계정 요청 ─ 사용자

    public static IServiceCollection AddAppRateLimits(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<RateLimitOptions>(config.GetSection("RateLimits"));
        services.AddSingleton<MailThrottle>();  // 칸들을 앱 전체가 같이 쓴다
        return services.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;  // 기본값은 503
            o.OnRejected = OnRejected;
            o.AddPolicy(AuthMail, ctx => Bucket(ClientKey(ctx.Connection.RemoteIpAddress), Limits(ctx).AuthMail));
            o.AddPolicy(AuthTry, ctx => Bucket(ClientKey(ctx.Connection.RemoteIpAddress), Limits(ctx).AuthTry));
            o.AddPolicy(Account, ctx => Bucket(
                ctx.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? ClientKey(ctx.Connection.RemoteIpAddress),  // 권한 검사가 먼저 돌아 늘 있다
                Limits(ctx).Account));
        });
    }

    // IP 칸 ─ IPv6는 /64 묶음(집 하나가 /64를 통째로 받는다), IPv4-mapped는 IPv4로, 없으면 한 칸
    public static string ClientKey(IPAddress? ip)
    {
        if (ip is null) return "none";                   // TEST 호스트는 IP를 비워 둔다
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();  // ::ffff:1.2.3.4 → 1.2.3.4
        if (ip.AddressFamily != AddressFamily.InterNetworkV6) return ip.ToString();
        var bytes = ip.GetAddressBytes();
        Array.Clear(bytes, 8, 8);                        // 뒤 64비트를 지운다
        return $"{new IPAddress(bytes)}/64";
    }

    static RateLimitOptions Limits(HttpContext ctx) =>
        ctx.RequestServices.GetRequiredService<IOptions<RateLimitOptions>>().Value;

    // 칸마다 통 하나 ─ 칸이 처음 생길 때 한 번 만든다
    static RateLimitPartition<string> Bucket(string key, BucketOptions b) =>
        RateLimitPartition.GetTokenBucketLimiter(key, _ => new TokenBucketRateLimiterOptions
        {
            TokenLimit = b.Limit,
            TokensPerPeriod = 1,
            ReplenishmentPeriod = b.Every,
            QueueLimit = 0,  // 기다리게 하지 않고 바로 거절
        });

    static async ValueTask OnRejected(OnRejectedContext ctx, CancellationToken ct)
    {
        if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))  // 표가 다시 생기기까지
            ctx.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        await TypedResults.Problem(statusCode: StatusCodes.Status429TooManyRequests,
            title: "요청이 너무 많습니다. 잠시 후 다시 시도해 주세요.").ExecuteAsync(ctx.HttpContext);
    }
}
