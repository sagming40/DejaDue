using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;

namespace DejaDue.Api.Tests;

public sealed class TestIpStartupFilter : IStartupFilter  // 시험용 헤더로 요청 IP를 끼운다 ─ TEST 호스트는 IP가 비어 있다
{
    public const string Header = "X-Test-Ip";

    public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
    {
        app.Use((ctx, nextMiddleware) =>  // 앱의 미들웨어보다 먼저 돈다
        {
            if (ctx.Request.Headers.TryGetValue(Header, out var ip))
                ctx.Connection.RemoteIpAddress = IPAddress.Parse(ip.ToString());
            return nextMiddleware(ctx);
        });
        next(app);
    };
}
