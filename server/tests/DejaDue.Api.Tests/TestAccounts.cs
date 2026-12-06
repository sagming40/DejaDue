using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using DejaDue.Api.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;   // WebApplicationFactory
using Microsoft.AspNetCore.TestHost;      // ConfigureTestServices
using Microsoft.Extensions.DependencyInjection;

namespace DejaDue.Api.Tests;

public static class TestAccounts
{
    public const string GoodPassword = "correct horse battery!";            // 12자 이상 + 기호
    public const string NoSymbolPassword = "correct horse battery staple";  // 길이✅, But 기호가 없다
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    // 다른 TEST와 동시에 돈다 ─ ID·MAIL을 매번 새로 만든다
    public static string NewName() => "u" + Guid.NewGuid().ToString("N")[..12];

    public static Task<HttpResponseMessage> Signup(HttpClient client, string userName, string email, string password) =>
        client.PostAsJsonAsync("/api/auth/signup", new { userName, email, password }, Ct);

    // 가입 후 CONFIRM MAIL의 LINK에서 userId·code를 꺼낸다
    public static async Task<(string UserId, string Code)> SignupForLink(ApiFactory factory, string name)
    {
        var email = $"{name}@example.com";
        var res = await Signup(factory.CreateClient(), name, email, GoodPassword);
        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);

        var mail = await factory.Mail.WaitForAsync(email, "DejaDue 가입 확인", Ct);
        return ParseLink(mail.Body);
    }

    // 메일 본문에서 userId·code를 꺼낸다 ─ path로 확인 · 재설정 링크를 가른다
    public static (string UserId, string Code) ParseLink(string body, string path = "confirm-email")
    {
        var link = Regex.Match(body, $@"/{path}\?userId=(?<userId>[^&\s]+)&code=(?<code>\S+)");  // 앞의 /까지 맞춰 경로 오타를 잡는다
        Assert.True(link.Success, $"메일에 /{path} 링크가 없다");
        return (link.Groups["userId"].Value, link.Groups["code"].Value);
    }

    // 가입 → 메일 확인까지 끝낸 계정 ─ LOGIN TEST의 출발점
    public static async Task<string> ConfirmedAccount(ApiFactory factory)
    {
        var name = NewName();
        var (userId, code) = await SignupForLink(factory, name);
        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/confirm-email", new { userId, code }, Ct);
        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        return name;
    }

    public static Task<HttpResponseMessage> Login(HttpClient client, string userName, string password, bool rememberMe = false) =>
        client.PostAsJsonAsync("/api/auth/login", new { userName, password, rememberMe }, Ct);

    public static async Task<bool> IsConfirmed(ApiFactory factory, string userName)
    {
        using var scope = factory.Services.CreateScope();
        var user = await scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>().FindByNameAsync(userName);
        return user!.EmailConfirmed;
    }

    // 로그인까지 한 client ─ COOKIE를 들고 다닌다. app은 기본 팩토리 또는 StampCheckedEveryRequest
    public static async Task<HttpClient> LoggedInClient(WebApplicationFactory<Program> app, string name, bool rememberMe = false)
    {
        var client = app.CreateClient();
        Assert.Equal(HttpStatusCode.NoContent, (await Login(client, name, GoodPassword, rememberMe)).StatusCode);
        return client;
    }

    // STAMP를 요청마다 검사하는 두 번째 앱 ─ "다른 기기 401"을 1분 기다리지 않고 본다 (운영은 1분, 0014)
    public static WebApplicationFactory<Program> StampCheckedEveryRequest(ApiFactory factory) =>
        factory.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
            s.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero)));
}
