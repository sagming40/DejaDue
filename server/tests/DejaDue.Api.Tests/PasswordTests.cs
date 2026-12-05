using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using static DejaDue.Api.Tests.TestAccounts;

namespace DejaDue.Api.Tests;

public class PasswordTests(ApiFactory factory)
{
    const string NewPassword = "brand new password!!";
    const string WrongPassword = "wrong password!!!!";
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    static Task<HttpResponseMessage> Change(HttpClient client, string currentPassword, string newPassword) =>
        client.PostAsJsonAsync("/api/auth/password", new { currentPassword, newPassword }, Ct);

    static Task<HttpResponseMessage> LogoutOthers(HttpClient client) =>
        client.PostAsync("/api/auth/logout-others", null, Ct);

    static Task<HttpResponseMessage> Me(HttpClient client) => client.GetAsync("/api/auth/me", Ct);

    static string AuthCookie(HttpResponseMessage res) =>
        Assert.Single(res.Headers.GetValues("Set-Cookie"), c => c.StartsWith(".AspNetCore.Identity.Application="));

    static async Task AssertFieldError(HttpResponseMessage res, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(field, Assert.Single(problem!.Errors).Key);
    }

    [Fact]
    public async Task Change_password_and_send_notice()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        var res = await Change(client, GoodPassword, NewPassword);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.DoesNotContain("expires=", AuthCookie(res), StringComparison.OrdinalIgnoreCase);  // 세션 COOKIE는 세션 COOKIE로
        var fresh = factory.CreateClient();
        Assert.Equal(HttpStatusCode.BadRequest, (await Login(fresh, name, GoodPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Login(fresh, name, NewPassword)).StatusCode);
        var mail = await factory.Mail.WaitForAsync($"{name}@example.com", "DejaDue 비밀번호 변경 안내", Ct);
        Assert.Contains("/forgot-password", mail.Body);
    }

    [Fact]
    public async Task Change_keeps_remember_me()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name, rememberMe: true);

        var res = await Change(client, GoodPassword, NewPassword);

        Assert.Contains("expires=", AuthCookie(res), StringComparison.OrdinalIgnoreCase);  // 다시 낸 COOKIE도 로그인 유지
    }

    [Fact]
    public async Task Change_keeps_this_device_and_logs_out_others()
    {
        await using var app = StampCheckedEveryRequest(factory);
        var name = await ConfirmedAccount(factory);
        var pc = await LoggedInClient(app, name);
        var phone = await LoggedInClient(app, name);

        Assert.Equal(HttpStatusCode.NoContent, (await Change(pc, GoodPassword, NewPassword)).StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await Me(pc)).StatusCode);               // 새 COOKIE로 유지
        Assert.Equal(HttpStatusCode.Unauthorized, (await Me(phone)).StatusCode);  // 옛 STAMP라 끊긴다
    }

    [Fact]
    public async Task Wrong_current_password_is_400_and_nothing_changes()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        await AssertFieldError(await Change(client, WrongPassword, NewPassword), "currentPassword");

        Assert.Equal(HttpStatusCode.NoContent, (await Login(factory.CreateClient(), name, GoodPassword)).StatusCode);
    }

    [Fact]
    public async Task Fifth_wrong_current_password_locks_like_login()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        for (var i = 1; i <= 4; i++)
            await AssertFieldError(await Change(client, WrongPassword, NewPassword), "currentPassword");
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Change(client, WrongPassword, NewPassword)).StatusCode);

        Assert.Equal(HttpStatusCode.TooManyRequests, (await Change(client, GoodPassword, NewPassword)).StatusCode);         // 맞아도
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Login(factory.CreateClient(), name, GoodPassword)).StatusCode);  // 로그인도 같은 잠금
    }

    [Fact]
    public async Task Weak_new_password_is_400_and_nothing_changes()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        await AssertFieldError(await Change(client, GoodPassword, NoSymbolPassword), "newPassword");

        Assert.Equal(HttpStatusCode.NoContent, (await Login(factory.CreateClient(), name, GoodPassword)).StatusCode);
    }

    [Fact]
    public async Task Logout_others_keeps_this_device()
    {
        await using var app = StampCheckedEveryRequest(factory);
        var name = await ConfirmedAccount(factory);
        var pc = await LoggedInClient(app, name);
        var phone = await LoggedInClient(app, name);

        Assert.Equal(HttpStatusCode.NoContent, (await LogoutOthers(pc)).StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await Me(pc)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Me(phone)).StatusCode);
    }

    [Fact]
    public async Task Logout_others_voids_unused_mail_links()
    {
        var name = await ConfirmedAccount(factory);
        var email = $"{name}@example.com";
        var client = await LoggedInClient(factory, name);
        await client.PostAsJsonAsync("/api/auth/forgot-password", new { email }, Ct);
        var mail = await factory.Mail.WaitForAsync(email, "DejaDue 비밀번호 재설정", Ct);
        var (userId, code) = ParseLink(mail.Body, "reset-password");

        Assert.Equal(HttpStatusCode.NoContent, (await LogoutOthers(client)).StatusCode);

        var res = await client.PostAsJsonAsync("/api/auth/reset-password", new { userId, code, newPassword = NewPassword }, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);  // TOKEN 안의 STAMP가 바뀌었다 (0016 감수할 것)
    }

    [Theory]
    [InlineData("/api/auth/password")]
    [InlineData("/api/auth/logout-others")]
    public async Task Without_cookie_is_401(string path)
    {
        var res = await factory.CreateClient().PostAsJsonAsync(path, new { currentPassword = GoodPassword, newPassword = NewPassword }, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Empty_body_is_400_on_both_fields()
    {
        var client = await LoggedInClient(factory, await ConfirmedAccount(factory));

        var res = await client.PostAsJsonAsync("/api/auth/password", new { }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(new[] { "currentPassword", "newPassword" }, problem!.Errors.Keys.Order(StringComparer.Ordinal));
    }
}
