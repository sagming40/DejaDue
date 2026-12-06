using System.Net;
using System.Net.Http.Json;
using System.Text;
using DejaDue.Api.Accounts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using static DejaDue.Api.Tests.TestAccounts;

namespace DejaDue.Api.Tests;

public class LoginTests(ApiFactory factory)
{
    const string WrongTitle = "ID 또는 비밀번호가 올바르지 않습니다.";
    const string LockedTitle = "로그인 시도가 너무 많습니다. 5분 뒤에 다시 시도해 주세요.";
    const string WrongPassword = "wrong password!!!!";  // 규칙은 맞지만(12자 · 기호) 틀린 비밀번호
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    static Task<HttpResponseMessage> Me(HttpClient client) => client.GetAsync("/api/auth/me", Ct);

    static async Task AssertProblem(HttpResponseMessage res, HttpStatusCode status, string title)
    {
        Assert.Equal(status, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal(title, problem!.Title);
    }

    // 응답 중 인증 COOKIE 한 줄 (이름은 Identity 기본값)
    static string AuthCookie(HttpResponseMessage res) =>
        Assert.Single(res.Headers.GetValues("Set-Cookie"), c => c.StartsWith(".AspNetCore.Identity.Application="));

    [Fact]
    public async Task Login_sets_cookie_and_me_returns_user()
    {
        var name = await ConfirmedAccount(factory);
        var client = factory.CreateClient();

        var res = await Login(client, name, GoodPassword);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        var cookie = AuthCookie(res);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("expires=", cookie, StringComparison.OrdinalIgnoreCase);  // 로그인 유지 끔 → 세션 COOKIE

        var me = await client.GetFromJsonAsync<MeResponse>("/api/auth/me", Ct);  // 같은 client가 COOKIE를 들고 간다
        Assert.Equal(name, me!.UserName);
        Assert.Equal($"{name}@example.com", me.Email);
    }

    [Fact]
    public async Task Remember_me_makes_persistent_cookie()
    {
        var name = await ConfirmedAccount(factory);

        var res = await Login(factory.CreateClient(), name, GoodPassword, rememberMe: true);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Contains("expires=", AuthCookie(res), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Me_without_cookie_is_401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await Me(factory.CreateClient())).StatusCode);  // 302가 아니라 401
    }

    [Fact]
    public async Task Wrong_password_and_unknown_id_are_the_same_400()
    {
        var name = await ConfirmedAccount(factory);
        var client = factory.CreateClient();

        await AssertProblem(await Login(client, name, WrongPassword), HttpStatusCode.BadRequest, WrongTitle);
        await AssertProblem(await Login(client, NewName(), GoodPassword), HttpStatusCode.BadRequest, WrongTitle);
    }

    [Fact]
    public async Task Unconfirmed_account_is_403_only_with_right_password()
    {
        var name = NewName();
        await SignupForLink(factory, name);  // 가입만 하고 확인은 안 한다
        var client = factory.CreateClient();

        var right = await Login(client, name, GoodPassword);
        await AssertProblem(right, HttpStatusCode.Forbidden, "메일 확인이 필요합니다.");
        Assert.False(right.Headers.Contains("Set-Cookie"));  // 로그인은 안 됐다

        // 틀린 비밀번호로는 "확인 전"을 알 수 없다
        await AssertProblem(await Login(client, name, WrongPassword), HttpStatusCode.BadRequest, WrongTitle);
    }

    [Fact]
    public async Task Fifth_failure_locks_even_the_right_password()
    {
        var name = await ConfirmedAccount(factory);
        var client = factory.CreateClient();

        for (var i = 1; i <= 4; i++)
            await AssertProblem(await Login(client, name, WrongPassword), HttpStatusCode.BadRequest, WrongTitle);

        await AssertProblem(await Login(client, name, WrongPassword), HttpStatusCode.TooManyRequests, LockedTitle);
        await AssertProblem(await Login(client, name, GoodPassword), HttpStatusCode.TooManyRequests, LockedTitle);  // 잠긴 동안엔 맞아도
    }

    [Fact]
    public async Task Logout_ends_session()
    {
        var name = await ConfirmedAccount(factory);
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.NoContent, (await Login(client, name, GoodPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Me(client)).StatusCode);

        var res = await client.PostAsync("/api/auth/logout", null, Ct);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Me(client)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,
            (await factory.CreateClient().PostAsync("/api/auth/logout", null, Ct)).StatusCode);  // COOKIE 없이도 204
    }

    [Fact]
    public async Task Deleted_account_cookie_is_401()
    {
        var name = await ConfirmedAccount(factory);
        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.NoContent, (await Login(client, name, GoodPassword)).StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            await users.DeleteAsync((await users.FindByNameAsync(name))!);
        }

        Assert.Equal(HttpStatusCode.Unauthorized, (await Me(client)).StatusCode);  // STAMP 검사(1분) 전이어도
    }

    [Theory]
    [InlineData("cross-site")]
    [InlineData("same-site")]   // sagming.com의 다른 하위 주소
    public async Task Other_site_login_is_403(string site)
    {
        var name = await ConfirmedAccount(factory);
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { userName = name, password = GoodPassword, rememberMe = false })
        };
        req.Headers.Add("Sec-Fetch-Site", site);

        var res = await factory.CreateClient().SendAsync(req, Ct);

        await AssertProblem(res, HttpStatusCode.Forbidden, "허용되지 않은 요청입니다.");
        Assert.False(res.Headers.Contains("Set-Cookie"));  // 맞는 비밀번호여도 handler까지 못 간다
    }

    [Fact]
    public async Task Empty_body_is_400_with_both_fields()
    {
        var res = await factory.CreateClient().PostAsync("/api/auth/login",
            new StringContent("{}", Encoding.UTF8, "application/json"), Ct);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(new[] { "password", "userName" }, problem!.Errors.Keys.Order());
    }
}
