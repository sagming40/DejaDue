using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;                // ConfigureTestServices
using Microsoft.Extensions.DependencyInjection;
using static DejaDue.Api.Tests.TestAccounts;

namespace DejaDue.Api.Tests;

public class RecoveryTests(ApiFactory factory)
{
    const string IdSubject = "DejaDue ID 안내";
    const string ResetSubject = "DejaDue 비밀번호 재설정";
    const string BadLinkTitle = "재설정 링크가 올바르지 않거나 만료되었습니다.";
    const string NewPassword = "brand new password!!";
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    Task<HttpResponseMessage> Post(string path, object body) =>
        factory.CreateClient().PostAsJsonAsync($"/api/auth/{path}", body, Ct);

    Task<HttpResponseMessage> Reset(string userId, string code, string newPassword) =>
        Post("reset-password", new { userId, code, newPassword });

    // 비밀번호 찾기 → 재설정 메일의 링크 (nth: 몇 번째 메일)
    async Task<(string UserId, string Code)> ForgotForLink(string name, int nth = 1)
    {
        var email = $"{name}@example.com";
        Assert.Equal(HttpStatusCode.Accepted, (await Post("forgot-password", new { email })).StatusCode);
        var mail = await factory.Mail.WaitForAsync(email, ResetSubject, Ct, nth);
        return ParseLink(mail.Body, "reset-password");
    }

    static async Task AssertBadLink(HttpResponseMessage res)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal(BadLinkTitle, problem!.Title);
    }

    [Fact]
    public async Task FindId_unconfirmed_gets_id_and_working_confirm_link()
    {
        var name = NewName();
        await SignupForLink(factory, name);  // 확인은 안 한다

        var res = await Post("find-id", new { email = $"{name}@example.com" });

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        Assert.Empty(await res.Content.ReadAsStringAsync(Ct));
        var mail = await factory.Mail.WaitForAsync($"{name}@example.com", IdSubject, Ct);
        Assert.Contains($"ID는 {name}입니다", mail.Body);
        var (userId, code) = ParseLink(mail.Body);  // 확인 링크도 같이 왔다 (0015)
        Assert.Equal(HttpStatusCode.NoContent, (await Post("confirm-email", new { userId, code })).StatusCode);
        Assert.True(await IsConfirmed(factory, name));
    }

    [Fact]
    public async Task FindId_confirmed_gets_id_only()
    {
        var name = await ConfirmedAccount(factory);

        Assert.Equal(HttpStatusCode.Accepted, (await Post("find-id", new { email = $"{name}@example.com" })).StatusCode);

        var mail = await factory.Mail.WaitForAsync($"{name}@example.com", IdSubject, Ct);
        Assert.Contains($"ID는 {name}입니다", mail.Body);
        Assert.DoesNotContain("confirm-email", mail.Body);
    }

    [Theory]
    [InlineData("find-id")]
    [InlineData("forgot-password")]
    public async Task Unknown_email_is_the_same_202(string path)
    {
        var res = await Post(path, new { email = $"{NewName()}@example.com" });

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        Assert.Empty(await res.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task Reset_changes_password()
    {
        var name = await ConfirmedAccount(factory);
        var (userId, code) = await ForgotForLink(name);

        Assert.Equal(HttpStatusCode.NoContent, (await Reset(userId, code, NewPassword)).StatusCode);

        var client = factory.CreateClient();
        Assert.Equal(HttpStatusCode.BadRequest, (await Login(client, name, GoodPassword)).StatusCode);  // 옛 비밀번호
        Assert.Equal(HttpStatusCode.NoContent, (await Login(client, name, NewPassword)).StatusCode);
    }

    [Fact]
    public async Task Used_link_and_earlier_link_are_400()
    {
        var name = await ConfirmedAccount(factory);
        var first = await ForgotForLink(name);
        var second = await ForgotForLink(name, nth: 2);
        Assert.Equal(HttpStatusCode.NoContent, (await Reset(second.UserId, second.Code, NewPassword)).StatusCode);

        await AssertBadLink(await Reset(second.UserId, second.Code, "another password!!"));  // 한 번 쓴 링크
        await AssertBadLink(await Reset(first.UserId, first.Code, "another password!!"));    // 그 전 링크 ─ STAMP가 바뀌었다
    }

    [Fact]
    public async Task Broken_links_are_the_same_400()
    {
        var name = NewName();
        var confirm = await SignupForLink(factory, name);  // 확인 링크 code를 재설정에 넣어 본다
        var (userId, code) = await ForgotForLink(name);

        await AssertBadLink(await Reset("not-a-guid", code, NewPassword));                            // ID 형식
        await AssertBadLink(await Reset(Guid.CreateVersion7().ToString(), code, NewPassword));        // 없는 계정
        await AssertBadLink(await Reset(userId, "!!!", NewPassword));                                 // Base64Url이 아니다
        await AssertBadLink(await Reset(userId, "abc", NewPassword));                                 // 풀리지만 TOKEN이 아니다
        await AssertBadLink(await Reset(confirm.UserId, confirm.Code, NewPassword));                  // 확인 TOKEN은 목적이 다르다
        Assert.Equal(HttpStatusCode.NoContent, (await Reset(userId, code, NewPassword)).StatusCode);  // 진짜 링크는 그대로
    }

    [Fact]
    public async Task Weak_password_is_400_and_link_still_works()
    {
        var name = await ConfirmedAccount(factory);
        var (userId, code) = await ForgotForLink(name);

        var weak = await Reset(userId, code, NoSymbolPassword);

        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        var problem = await weak.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal("newPassword", Assert.Single(problem!.Errors).Key);
        Assert.Equal(HttpStatusCode.NoContent, (await Reset(userId, code, NewPassword)).StatusCode);  // STAMP 그대로 ─ 같은 링크
    }

    [Fact]
    public async Task Reset_logs_out_other_devices()
    {
        // 이 TEST만 STAMP를 요청마다 검사한다 ─ 운영은 1분 (0014)
        await using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(s =>
            s.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.Zero)));
        var name = await ConfirmedAccount(factory);
        var phone = app.CreateClient();
        Assert.Equal(HttpStatusCode.NoContent, (await Login(phone, name, GoodPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await phone.GetAsync("/api/auth/me", Ct)).StatusCode);

        var (userId, code) = await ForgotForLink(name);
        Assert.Equal(HttpStatusCode.NoContent, (await Reset(userId, code, NewPassword)).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await phone.GetAsync("/api/auth/me", Ct)).StatusCode);
    }

    [Fact]
    public async Task Reset_unlocks_account()
    {
        var name = await ConfirmedAccount(factory);
        var client = factory.CreateClient();
        for (var i = 1; i <= 5; i++) await Login(client, name, "wrong password!!!!");
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Login(client, name, GoodPassword)).StatusCode);

        var (userId, code) = await ForgotForLink(name);
        Assert.Equal(HttpStatusCode.NoContent, (await Reset(userId, code, NewPassword)).StatusCode);

        Assert.Equal(HttpStatusCode.NoContent, (await Login(client, name, NewPassword)).StatusCode);  // 5분을 안 기다려도
    }

    [Fact]
    public async Task Reset_confirms_unconfirmed_email()
    {
        var name = NewName();
        await SignupForLink(factory, name);
        var (userId, code) = await ForgotForLink(name);  // 확인 전이어도 재설정 메일이 온다

        Assert.Equal(HttpStatusCode.NoContent, (await Reset(userId, code, NewPassword)).StatusCode);

        Assert.True(await IsConfirmed(factory, name));
        Assert.Equal(HttpStatusCode.NoContent, (await Login(factory.CreateClient(), name, NewPassword)).StatusCode);  // 403이 아니다
    }

    [Theory]
    [InlineData("find-id", new[] { "email" })]
    [InlineData("forgot-password", new[] { "email" })]
    [InlineData("reset-password", new[] { "code", "newPassword", "userId" })]
    public async Task Empty_body_is_400_on_each_field(string path, string[] fields)
    {
        var res = await Post(path, new { });

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(fields, problem!.Errors.Keys.Order(StringComparer.Ordinal));
    }
}
