using System.Net;
using System.Net.Http.Json;
using DejaDue.Api.Accounts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static DejaDue.Api.Tests.TestAccounts;

namespace DejaDue.Api.Tests;

public class ChangeEmailTests(ApiFactory factory)
{
    const string LinkSubject = "DejaDue 새 메일 주소 확인";
    const string BadLinkTitle = "메일 변경 링크가 올바르지 않거나 만료되었습니다.";
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    static string NewAddress() => $"{NewName()}@example.com";

    static Task<HttpResponseMessage> Request(HttpClient client, string newEmail, string password = GoodPassword) =>
        client.PostAsJsonAsync("/api/auth/email", new { newEmail, password }, Ct);

    static Task<HttpResponseMessage> Resend(HttpClient client) =>
        client.PostAsync("/api/auth/email/resend", null, Ct);

    static Task<HttpResponseMessage> Confirm(HttpClient client, string userId, string code) =>
        client.PostAsJsonAsync("/api/auth/change-email", new { userId, code }, Ct);

    static async Task<MeResponse> Me(HttpClient client) =>
        (await client.GetFromJsonAsync<MeResponse>("/api/auth/me", Ct))!;

    // 새 주소로 온 확인 메일의 링크 (nth: 몇 번째 메일)
    async Task<(string UserId, string Code)> LinkTo(string newEmail, int nth = 1)
    {
        var mail = await factory.Mail.WaitForAsync(newEmail, LinkSubject, Ct, nth);
        return ParseLink(mail.Body, "change-email");
    }

    static async Task AssertBadLink(HttpResponseMessage res)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal(BadLinkTitle, problem!.Title);
    }

    static async Task AssertFieldError(HttpResponseMessage res, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(field, Assert.Single(problem!.Errors).Key);
    }

    [Fact]
    public async Task Request_keeps_old_email_until_confirmed()
    {
        var name = await ConfirmedAccount(factory);
        var oldEmail = $"{name}@example.com";
        var client = await LoggedInClient(factory, name);
        var newEmail = NewAddress();

        var res = await Request(client, newEmail);

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        Assert.Empty(await res.Content.ReadAsStringAsync(Ct));
        var me = await Me(client);
        Assert.Equal(oldEmail, me.Email);
        Assert.Equal(newEmail, me.PendingEmail);
        await LinkTo(newEmail);  // 새 주소로 LINK가 왔다
        await factory.CreateClient().PostAsJsonAsync("/api/auth/find-id", new { email = oldEmail }, Ct);
        await factory.Mail.WaitForAsync(oldEmail, "DejaDue ID 안내", Ct);  // 찾기 메일은 아직 옛 주소로
    }

    [Fact]
    public async Task Confirm_changes_email_and_tells_old_address()
    {
        var name = await ConfirmedAccount(factory);
        var oldEmail = $"{name}@example.com";
        var newEmail = NewAddress();
        Assert.Equal(HttpStatusCode.Accepted, (await Request(await LoggedInClient(factory, name), newEmail)).StatusCode);
        var (userId, code) = await LinkTo(newEmail);

        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(factory.CreateClient(), userId, code)).StatusCode);  // LOGIN 없이

        var me = await Me(await LoggedInClient(factory, name));
        Assert.Equal(newEmail, me.Email);
        Assert.Null(me.PendingEmail);
        var notice = await factory.Mail.WaitForAsync(oldEmail, "DejaDue 메일 주소 변경 완료 안내", Ct);
        Assert.Contains(newEmail, notice.Body);
        await AssertBadLink(await Confirm(factory.CreateClient(), userId, code));  // 같은 LINK 두 번째
    }

    [Fact]
    public async Task Only_the_latest_link_works()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);
        var first = NewAddress();
        var second = NewAddress();
        await Request(client, first);
        await Request(client, second);
        var firstLink = await LinkTo(first);
        var secondLink = await LinkTo(second);

        await AssertBadLink(await Confirm(factory.CreateClient(), firstLink.UserId, firstLink.Code));  // 대기 칸은 이제 second
        Assert.Equal(HttpStatusCode.NoContent,
            (await Confirm(factory.CreateClient(), secondLink.UserId, secondLink.Code)).StatusCode);
        Assert.Equal(second, (await Me(await LoggedInClient(factory, name))).Email);
    }

    [Fact]
    public async Task Broken_links_are_the_same_400()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);
        var newEmail = NewAddress();
        await Request(client, newEmail);
        var (userId, code) = await LinkTo(newEmail);
        await client.PostAsJsonAsync("/api/auth/forgot-password", new { email = $"{name}@example.com" }, Ct);
        var resetMail = await factory.Mail.WaitForAsync($"{name}@example.com", "DejaDue 비밀번호 재설정", Ct);
        var reset = ParseLink(resetMail.Body, "reset-password");
        var anon = factory.CreateClient();

        await AssertBadLink(await Confirm(anon, "not-a-guid", code));                      // ID 형식
        await AssertBadLink(await Confirm(anon, Guid.CreateVersion7().ToString(), code));  // 없는 계정
        await AssertBadLink(await Confirm(anon, userId, "!!!"));                           // Base64Url이 아니다
        await AssertBadLink(await Confirm(anon, userId, "abc"));                           // 풀리지만 TOKEN이 아니다
        await AssertBadLink(await Confirm(anon, reset.UserId, reset.Code));                // 재설정 TOKEN은 목적이 다르다
        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(anon, userId, code)).StatusCode);  // 진짜 LINK는 그대로
    }

    [Fact]
    public async Task Taken_email_gets_notice_instead_of_link()
    {
        var taken = $"{await ConfirmedAccount(factory)}@example.com";
        var client = await LoggedInClient(factory, await ConfirmedAccount(factory));

        var res = await Request(client, taken);

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);       // 새 주소와 같은 응답
        Assert.Equal(taken, (await Me(client)).PendingEmail);         // 화면도 같은 "확인 대기"
        var notice = await factory.Mail.WaitForAsync(taken, "DejaDue 메일 주소 변경 안내", Ct);
        Assert.DoesNotContain("change-email", notice.Body);
    }

    [Fact]
    public async Task Address_taken_before_confirm_is_400()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);
        var newName = NewName();
        var newEmail = $"{newName}@example.com";
        await Request(client, newEmail);
        var (userId, code) = await LinkTo(newEmail);
        Assert.Equal(HttpStatusCode.Accepted,
            (await Signup(factory.CreateClient(), newName, newEmail, GoodPassword)).StatusCode);  // 그사이 누가 그 주소로 가입

        var res = await Confirm(factory.CreateClient(), userId, code);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal("다른 계정에서 이미 사용 중인 메일 주소입니다.", problem!.Title);
        Assert.Equal($"{name}@example.com", (await Me(client)).Email);
    }

    [Fact]
    public async Task Wrong_password_is_400_and_nothing_pending()
    {
        var client = await LoggedInClient(factory, await ConfirmedAccount(factory));

        await AssertFieldError(await Request(client, NewAddress(), "wrong password!!!!"), "password");

        Assert.Null((await Me(client)).PendingEmail);
    }

    [Fact]
    public async Task Current_email_is_400_even_in_other_case()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        await AssertFieldError(await Request(client, $"{name.ToUpperInvariant()}@EXAMPLE.COM"), "newEmail");
    }

    [Fact]
    public async Task Confirm_keeps_opener_and_logs_out_others()
    {
        await using var app = StampCheckedEveryRequest(factory);
        var name = await ConfirmedAccount(factory);
        var pc = await LoggedInClient(app, name);
        var phone = await LoggedInClient(app, name);
        var newEmail = NewAddress();
        await Request(pc, newEmail);
        var (userId, code) = await LinkTo(newEmail);

        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(pc, userId, code)).StatusCode);  // LOGIN한 브라우저에서 연다

        Assert.Equal(newEmail, (await Me(pc)).Email);  // 새 COOKIE로 유지
        Assert.Equal(HttpStatusCode.Unauthorized, (await phone.GetAsync("/api/auth/me", Ct)).StatusCode);
    }

    [Fact]
    public async Task Resend_sends_a_new_link_that_works()
    {
        var client = await LoggedInClient(factory, await ConfirmedAccount(factory));
        var newEmail = NewAddress();
        await Request(client, newEmail);
        await LinkTo(newEmail);

        Assert.Equal(HttpStatusCode.Accepted, (await Resend(client)).StatusCode);

        var (userId, code) = await LinkTo(newEmail, nth: 2);
        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(factory.CreateClient(), userId, code)).StatusCode);
    }

    [Fact]
    public async Task Password_change_voids_link_and_resend_recovers()
    {
        var client = await LoggedInClient(factory, await ConfirmedAccount(factory));
        var newEmail = NewAddress();
        await Request(client, newEmail);
        var old = await LinkTo(newEmail);
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsJsonAsync("/api/auth/password",
            new { currentPassword = GoodPassword, newPassword = "brand new password!!" }, Ct)).StatusCode);

        await AssertBadLink(await Confirm(factory.CreateClient(), old.UserId, old.Code));  // STAMP가 바뀌었다 (0016)
        Assert.Equal(newEmail, (await Me(client)).PendingEmail);                           // 대기 칸은 남아 있다

        Assert.Equal(HttpStatusCode.Accepted, (await Resend(client)).StatusCode);
        var (userId, code) = await LinkTo(newEmail, nth: 2);
        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(factory.CreateClient(), userId, code)).StatusCode);
    }

    [Theory]
    [InlineData("/api/auth/email")]
    [InlineData("/api/auth/email/resend")]
    public async Task Without_cookie_is_401(string path)
    {
        var res = await factory.CreateClient().PostAsJsonAsync(path, new { newEmail = NewAddress(), password = GoodPassword }, Ct);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Request_empty_body_is_400_on_both_fields()
    {
        var client = await LoggedInClient(factory, await ConfirmedAccount(factory));

        var res = await client.PostAsJsonAsync("/api/auth/email", new { }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(new[] { "newEmail", "password" }, problem!.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Confirm_empty_body_is_400_on_both_fields()
    {
        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/change-email", new { }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(new[] { "code", "userId" }, problem!.Errors.Keys.Order(StringComparer.Ordinal));
    }
}
