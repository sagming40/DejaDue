using System.Net;
using System.Net.Http.Json;
using DejaDue.Api.Accounts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using static DejaDue.Api.Tests.TestAccounts;

namespace DejaDue.Api.Tests;

public class ConfirmEmailTests(ApiFactory factory)
{
    const string BadLinkTitle = "확인 링크가 올바르지 않거나 만료되었습니다.";
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    static Task<HttpResponseMessage> Confirm(HttpClient client, string userId, string code) =>
        client.PostAsJsonAsync("/api/auth/confirm-email", new { userId, code }, Ct);

    static Task<HttpResponseMessage> Resend(HttpClient client, string userName) =>
        client.PostAsJsonAsync("/api/auth/confirm-email/resend", new { userName }, Ct);

    async Task<bool> IsConfirmed(string userName)
    {
        using var scope = factory.Services.CreateScope();
        var user = await scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>().FindByNameAsync(userName);
        return user!.EmailConfirmed;
    }

    async Task AssertBadLink(HttpResponseMessage res)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal(BadLinkTitle, problem!.Title);
    }

    [Fact]
    public async Task Link_confirms_email()
    {
        var name = NewName();
        var (userId, code) = await SignupForLink(factory, name);

        var res = await Confirm(factory.CreateClient(), userId, code);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.True(await IsConfirmed(name));
    }

    [Fact]
    public async Task Same_link_twice_is_still_204()
    {
        var client = factory.CreateClient();
        var (userId, code) = await SignupForLink(factory, NewName());

        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(client, userId, code)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(client, userId, code)).StatusCode);  // 두 번 눌러도 · 두 기기에서 열어도
    }

    [Fact]
    public async Task Other_users_code_is_400()
    {
        var mine = NewName();
        var (myId, _) = await SignupForLink(factory, mine);
        var (_, otherCode) = await SignupForLink(factory, NewName());

        await AssertBadLink(await Confirm(factory.CreateClient(), myId, otherCode));  // TOKEN은 그 USER에게만 맞는다
        Assert.False(await IsConfirmed(mine));
    }

    [Fact]
    public async Task Broken_links_are_the_same_400()
    {
        var client = factory.CreateClient();
        var name = NewName();
        var (userId, code) = await SignupForLink(factory, name);

        await AssertBadLink(await Confirm(client, "not-a-guid", code));                      // ID 형식
        await AssertBadLink(await Confirm(client, Guid.CreateVersion7().ToString(), code));  // 없는 계정
        await AssertBadLink(await Confirm(client, userId, "!!!"));                           // Base64Url이 아니다
        await AssertBadLink(await Confirm(client, userId, "abc"));                           // 풀리지만 TOKEN이 아니다
        Assert.False(await IsConfirmed(name));
    }

    [Fact]
    public async Task Empty_body_is_400_on_each_field()
    {
        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/confirm-email", new { }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(new[] { "code", "userId" }, problem!.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Resend_sends_a_new_link_that_works()
    {
        var client = factory.CreateClient();
        var name = NewName();
        await SignupForLink(factory, name);

        var res = await Resend(client, name);

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        Assert.Empty(await res.Content.ReadAsStringAsync(Ct));
        var second = await factory.Mail.WaitForAsync($"{name}@example.com", "DejaDue 가입 확인", Ct, nth: 2);
        var (userId, code) = ParseLink(second.Body);
        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(client, userId, code)).StatusCode);
        Assert.True(await IsConfirmed(name));
    }

    [Fact]
    public async Task Confirmed_account_gets_no_new_link()
    {
        var client = factory.CreateClient();
        var name = NewName();
        var email = $"{name}@example.com";
        var (userId, code) = await SignupForLink(factory, name);
        Assert.Equal(HttpStatusCode.NoContent, (await Confirm(client, userId, code)).StatusCode);

        Assert.Equal(HttpStatusCode.Accepted, (await Resend(client, name)).StatusCode);

        // 줄은 한 통씩 차례로 보낸다 ─ 뒤에 넣은 안내 메일이 오면 앞의 것은 이미 다 갔다
        Assert.Equal(HttpStatusCode.Accepted, (await Signup(client, NewName(), email, GoodPassword)).StatusCode);
        await factory.Mail.WaitForAsync(email, "DejaDue 가입 안내", Ct);
        Assert.Equal(1, factory.Mail.Count(email, "DejaDue 가입 확인"));  // 가입 때 한 통뿐
    }

    [Fact]
    public async Task Unknown_userName_is_the_same_202()
    {
        var res = await Resend(factory.CreateClient(), NewName());

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        Assert.Empty(await res.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task Resend_empty_body_is_400_on_userName()
    {
        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/confirm-email/resend", new { }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal("userName", Assert.Single(problem!.Errors).Key);
    }
}
