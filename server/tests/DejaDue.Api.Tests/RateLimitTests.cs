using System.Net;
using System.Net.Http.Json;
using DejaDue.Api.RateLimits;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using static DejaDue.Api.Tests.TestAccounts;

namespace DejaDue.Api.Tests;

public class RateLimitTests(ApiFactory factory)
{
    const string ResetSubject = "DejaDue 비밀번호 재설정";
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    // 수치를 작게 + 시험용 IP ─ 테스트마다 새로 띄워서 통이 섞이지 않는다. 메일 · DB는 기본 앱과 같다
    WebApplicationFactory<Program> Limited(int recipientLimit = 1, int recipientPerDay = 2) =>
        factory.WithWebHostBuilder(b =>
        {
            foreach (var policy in new[] { "AuthMail", "AuthTry", "Account" })
            {
                b.UseSetting($"RateLimits:{policy}:Limit", "2");
                b.UseSetting($"RateLimits:{policy}:Every", "01:00:00");  // 테스트 도중엔 다시 안 채워진다
            }
            b.UseSetting("RateLimits:Recipient:Limit", recipientLimit.ToString());
            b.UseSetting("RateLimits:Recipient:Every", "01:00:00");
            b.UseSetting("RateLimits:Recipient:PerDay", recipientPerDay.ToString());
            b.ConfigureTestServices(s => s.AddSingleton<IStartupFilter, TestIpStartupFilter>());
        });

    static HttpClient From(WebApplicationFactory<Program> app, string ip)
    {
        var client = app.CreateClient();
        SetIp(client, ip);
        return client;
    }

    static void SetIp(HttpClient client, string ip)
    {
        client.DefaultRequestHeaders.Remove(TestIpStartupFilter.Header);
        client.DefaultRequestHeaders.Add(TestIpStartupFilter.Header, ip);
    }

    static Task<HttpResponseMessage> Forgot(HttpClient client, string email) =>
        client.PostAsJsonAsync("/api/auth/forgot-password", new { email }, Ct);

    static string Email(string name) => $"{name}@example.com";

    [Fact]
    public async Task Mail_policy_rejects_per_ip_with_retry_after()
    {
        await using var app = Limited();
        var client = From(app, "10.0.0.1");

        Assert.Equal(HttpStatusCode.Accepted, (await Forgot(client, "nobody@example.com")).StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, (await Forgot(client, "nobody@example.com")).StatusCode);
        var res = await Forgot(client, "nobody@example.com");

        Assert.Equal(HttpStatusCode.TooManyRequests, res.StatusCode);
        Assert.True(res.Headers.RetryAfter?.Delta > TimeSpan.Zero);  // 언제 다시 되는지
        var problem = await res.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal("요청이 너무 많습니다. 잠시 후 다시 시도해 주세요.", problem!.Title);
        var findId = await client.PostAsJsonAsync("/api/auth/find-id", new { email = "nobody@example.com" }, Ct);
        Assert.Equal(HttpStatusCode.TooManyRequests, findId.StatusCode);  // 같은 정책은 통 하나를 같이 쓴다
        Assert.Equal(HttpStatusCode.Accepted, (await Forgot(From(app, "10.0.0.2"), "nobody@example.com")).StatusCode);  // 다른 IP는 따로
    }

    [Fact]
    public async Task Rejected_request_sends_no_mail()
    {
        var a = await ConfirmedAccount(factory);
        var b = await ConfirmedAccount(factory);
        await using var app = Limited();
        var client = From(app, "10.0.1.1");
        await Forgot(client, "nobody@example.com");
        await Forgot(client, "nobody@example.com");  // 통을 비운다

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Forgot(client, Email(a))).StatusCode);

        await Forgot(From(app, "10.0.1.2"), Email(b));  // 메일 줄은 순서대로 ─ b 메일이 오면 a 차례는 이미 지났다
        await factory.Mail.WaitForAsync(Email(b), ResetSubject, Ct);
        Assert.Equal(0, factory.Mail.Count(Email(a), ResetSubject));
    }

    [Fact]
    public async Task Try_policy_rejects_third_login()
    {
        await using var app = Limited();
        var client = From(app, "10.0.2.1");

        Assert.Equal(HttpStatusCode.BadRequest, (await Login(client, "nobodylogin", "wrong password!!!!")).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await Login(client, "nobodylogin", "wrong password!!!!")).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Login(client, "nobodylogin", "wrong password!!!!")).StatusCode);
    }

    [Fact]
    public async Task Account_policy_counts_per_user_not_ip()
    {
        var a = await ConfirmedAccount(factory);
        var b = await ConfirmedAccount(factory);
        await using var app = Limited();
        var aClient = From(app, "10.0.3.1");
        var bClient = From(app, "10.0.3.2");  // 로그인은 auth-try(IP) ─ 따로 해야 그 통을 안 건드린다
        Assert.Equal(HttpStatusCode.NoContent, (await Login(aClient, a, GoodPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Login(bClient, b, GoodPassword)).StatusCode);
        SetIp(aClient, "10.0.3.9");
        SetIp(bClient, "10.0.3.9");  // 이제 같은 IP

        for (var i = 0; i < 2; i++)
            Assert.Equal(HttpStatusCode.NoContent, (await aClient.PostAsync("/api/auth/logout-others", null, Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await aClient.PostAsync("/api/auth/logout-others", null, Ct)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await bClient.PostAsync("/api/auth/logout-others", null, Ct)).StatusCode);
    }

    [Fact]
    public async Task Recipient_limit_is_silent_and_ignores_case()
    {
        var a = await ConfirmedAccount(factory);
        var b = await ConfirmedAccount(factory);
        await using var app = Limited();

        Assert.Equal(HttpStatusCode.Accepted, (await Forgot(From(app, "10.0.4.1"), Email(a))).StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, (await Forgot(From(app, "10.0.4.2"), Email(a).ToUpperInvariant())).StatusCode);  // 응답은 같다

        await Forgot(From(app, "10.0.4.3"), Email(b));
        await factory.Mail.WaitForAsync(Email(b), ResetSubject, Ct);
        Assert.Equal(1, factory.Mail.Count(Email(a), ResetSubject));
    }

    [Fact]
    public async Task Recipient_daily_cap()
    {
        var a = await ConfirmedAccount(factory);
        var b = await ConfirmedAccount(factory);
        await using var app = Limited(recipientLimit: 100, recipientPerDay: 2);  // 1분 제한은 풀고 하루 상한만

        for (var i = 1; i <= 3; i++)
            await Forgot(From(app, $"10.0.5.{i}"), Email(a));

        await Forgot(From(app, "10.0.5.9"), Email(b));
        await factory.Mail.WaitForAsync(Email(b), ResetSubject, Ct);
        Assert.Equal(2, factory.Mail.Count(Email(a), ResetSubject));
    }

    [Fact]
    public async Task Security_notices_are_not_limited()
    {
        var name = await ConfirmedAccount(factory);
        await using var app = Limited();
        var client = From(app, "10.0.6.1");
        Assert.Equal(HttpStatusCode.NoContent, (await Login(client, name, GoodPassword)).StatusCode);
        const string other = "brand new password!!";

        await client.PostAsJsonAsync("/api/auth/password", new { currentPassword = GoodPassword, newPassword = other }, Ct);
        await client.PostAsJsonAsync("/api/auth/password", new { currentPassword = other, newPassword = GoodPassword }, Ct);

        await factory.Mail.WaitForAsync(Email(name), "DejaDue 비밀번호 변경 안내", Ct, nth: 2);  // 1분 안에 두 통 다 온다
    }

    [Fact]
    public async Task Me_and_health_are_not_limited()
    {
        var name = await ConfirmedAccount(factory);
        await using var app = Limited();
        var client = From(app, "10.0.7.1");
        Assert.Equal(HttpStatusCode.NoContent, (await Login(client, name, GoodPassword)).StatusCode);

        for (var i = 0; i < 10; i++)
        {
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/auth/me", Ct)).StatusCode);
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/health", Ct)).StatusCode);
        }
    }

    [Theory]
    [InlineData("203.0.113.7", "203.0.113.7")]
    [InlineData("::ffff:203.0.113.7", "203.0.113.7")]           // IPv4-mapped → IPv4
    [InlineData("2001:db8:1:2:aaaa::1", "2001:db8:1:2::/64")]
    [InlineData("2001:db8:1:2:bbbb::9", "2001:db8:1:2::/64")]   // 같은 /64는 같은 칸
    public void Client_key_groups_addresses(string ip, string expected)
    {
        Assert.Equal(expected, RateLimitPolicies.ClientKey(IPAddress.Parse(ip)));
    }

    [Fact]
    public void Client_key_without_ip_is_one_bucket()
    {
        Assert.Equal("none", RateLimitPolicies.ClientKey(null));
    }
}
