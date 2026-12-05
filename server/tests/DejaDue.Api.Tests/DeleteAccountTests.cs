using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using DejaDue.Api.Accounts;
using DejaDue.Api.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static DejaDue.Api.Tests.TestAccounts;

namespace DejaDue.Api.Tests;

public class DeleteAccountTests(ApiFactory factory)
{
    const string WrongPassword = "wrong password!!!!";
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    static Task<HttpResponseMessage> Delete(HttpClient client, string password) =>
        client.PostAsJsonAsync("/api/auth/delete-account", new { password }, Ct);

    static Task<HttpResponseMessage> Me(HttpClient client) => client.GetAsync("/api/auth/me", Ct);

    async Task<bool> Exists(string name)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>().FindByNameAsync(name) is not null;
    }

    static async Task AssertFieldError(HttpResponseMessage res, string field)
    {
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(field, Assert.Single(problem!.Errors).Key);
    }

    // user_id 칸이 있는 모든 표에서 그 사용자 행 수 ─ M3 표가 생기면 저절로 같이 센다 (0017)
    async Task<Dictionary<string, int>> RowsOf(Guid userId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var tables = await db.Database.SqlQuery<string>($"""
            SELECT table_name AS "Value" FROM information_schema.columns
            WHERE table_schema = 'public' AND column_name = 'user_id'
            """).ToListAsync(Ct);

        var rows = new Dictionary<string, int> { ["users"] = await db.Users.CountAsync(u => u.Id == userId, Ct) };
        foreach (var t in tables)
        {
            var sql = $"SELECT count(*)::int AS \"Value\" FROM \"{t}\" WHERE user_id = {{0}}";  // 표 이름은 DB 목록에서 온 값 ─ 매개변수로 못 넘겨서 글자로 조립
            rows[t] = await db.Database.SqlQueryRaw<int>(sql, userId).SingleAsync(Ct);  // userId는 {0} 자리에 매개변수로
        }
        return rows;
    }

    // Identity 표 3개에 행을 하나씩 ─ 0건 확인이 "원래 없어서 0"이 되지 않게
    async Task<Guid> SeedIdentityRows(string name)
    {
        using var scope = factory.Services.CreateScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var user = (await users.FindByNameAsync(name))!;
        Assert.True((await users.AddClaimAsync(user, new Claim("test", "seed"))).Succeeded);
        Assert.True((await users.AddLoginAsync(user, new UserLoginInfo("Test", name, "Test"))).Succeeded);
        Assert.True((await users.SetAuthenticationTokenAsync(user, "Test", "seed", "x")).Succeeded);
        return user.Id;
    }

    [Fact]
    public async Task Delete_signs_out_and_sends_notice()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        var res = await Delete(client, GoodPassword);

        Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
        Assert.Contains(res.Headers.GetValues("Set-Cookie"), c => c.Contains("1970"));  // 이 기기 COOKIE 지움
        Assert.Equal(HttpStatusCode.Unauthorized, (await Me(client)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await Delete(client, GoodPassword)).StatusCode);  // 두 번 눌러도
        Assert.False(await Exists(name));
        var mail = await factory.Mail.WaitForAsync($"{name}@example.com", "DejaDue 탈퇴 완료 안내", Ct);
        Assert.Contains(name, mail.Body);
    }

    [Fact]
    public async Task Delete_removes_every_row_of_the_user()
    {
        var name = await ConfirmedAccount(factory);
        var userId = await SeedIdentityRows(name);
        var before = await RowsOf(userId);
        foreach (var t in new[] { "users", "user_claims", "user_logins", "user_tokens" })
            Assert.Equal(1, before[t]);

        Assert.Equal(HttpStatusCode.NoContent, (await Delete(await LoggedInClient(factory, name), GoodPassword)).StatusCode);

        Assert.All(await RowsOf(userId), kv => Assert.True(kv.Value == 0, $"{kv.Key}에 {kv.Value}행 남음"));
    }

    [Fact]
    public async Task Every_foreign_key_to_users_cascades()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var keys = await db.Database.SqlQuery<string>($"""
            SELECT conrelid::regclass::text || ' ' || confdeltype::text AS "Value" FROM pg_constraint
            WHERE contype = 'f' AND confrelid = 'users'::regclass
            """).ToListAsync(Ct);

        Assert.True(keys.Count >= 3, "users를 가리키는 외래 키가 없다");  // 0개면 아무것도 안 본 것
        Assert.All(keys, k => Assert.EndsWith(" c", k));  // c = ON DELETE CASCADE ─ M3 표가 빠뜨리면 여기서 잡힌다
    }

    [Fact]
    public async Task Wrong_password_is_400_and_account_stays()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        await AssertFieldError(await Delete(client, WrongPassword), "password");

        Assert.True(await Exists(name));
        Assert.Equal(HttpStatusCode.OK, (await Me(client)).StatusCode);
    }

    [Fact]
    public async Task Fifth_wrong_password_locks()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);

        for (var i = 0; i < 4; i++)
            Assert.Equal(HttpStatusCode.BadRequest, (await Delete(client, WrongPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Delete(client, WrongPassword)).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Delete(client, GoodPassword)).StatusCode);  // 잠긴 동안은 맞아도

        Assert.True(await Exists(name));
    }

    [Fact]
    public async Task Anonymous_is_401()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, (await Delete(factory.CreateClient(), GoodPassword)).StatusCode);
    }

    [Fact]
    public async Task Empty_body_is_400()
    {
        var client = await LoggedInClient(factory, await ConfirmedAccount(factory));

        var res = await client.PostAsJsonAsync("/api/auth/delete-account", new { }, Ct);

        await AssertFieldError(res, "password");
    }

    [Fact]
    public async Task Other_device_is_logged_out()
    {
        var name = await ConfirmedAccount(factory);
        var pc = await LoggedInClient(factory, name);
        var phone = await LoggedInClient(factory, name);

        Assert.Equal(HttpStatusCode.NoContent, (await Delete(pc, GoodPassword)).StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await Me(phone)).StatusCode);  // CurrentUser가 사용자를 못 찾는다
    }

    [Fact]
    public async Task Other_users_are_untouched()
    {
        var a = await ConfirmedAccount(factory);
        var b = await ConfirmedAccount(factory);
        var bClient = await LoggedInClient(factory, b);

        Assert.Equal(HttpStatusCode.NoContent, (await Delete(await LoggedInClient(factory, a), GoodPassword)).StatusCode);

        Assert.True(await Exists(b));
        Assert.Equal(HttpStatusCode.OK, (await Me(bClient)).StatusCode);
    }

    [Fact]
    public async Task Same_name_and_email_can_sign_up_again()
    {
        var name = NewName();
        var (oldId, oldCode) = await SignupForLink(factory, name);
        var confirm = await factory.CreateClient().PostAsJsonAsync("/api/auth/confirm-email", new { userId = oldId, code = oldCode }, Ct);
        Assert.Equal(HttpStatusCode.NoContent, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await Delete(await LoggedInClient(factory, name), GoodPassword)).StatusCode);

        var res = await Signup(factory.CreateClient(), name, $"{name}@example.com", GoodPassword);

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        var mail = await factory.Mail.WaitForAsync($"{name}@example.com", "DejaDue 가입 확인", Ct, nth: 2);
        var (newId, _) = ParseLink(mail.Body);
        Assert.NotEqual(oldId, newId);  // 새 사용자 키 ─ 옛 COOKIE · 링크와 안 섞인다
    }

    [Fact]
    public async Task Links_sent_before_delete_stop_working()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);
        await factory.CreateClient().PostAsJsonAsync("/api/auth/forgot-password", new { email = $"{name}@example.com" }, Ct);
        var mail = await factory.Mail.WaitForAsync($"{name}@example.com", "DejaDue 비밀번호 재설정", Ct);
        var (userId, code) = ParseLink(mail.Body, "reset-password");

        Assert.Equal(HttpStatusCode.NoContent, (await Delete(client, GoodPassword)).StatusCode);

        var res = await factory.CreateClient().PostAsJsonAsync("/api/auth/reset-password",
            new { userId, code, newPassword = "brand new password!!" }, Ct);
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task Cross_site_is_403_and_account_stays()
    {
        var name = await ConfirmedAccount(factory);
        var client = await LoggedInClient(factory, name);
        var req = new HttpRequestMessage(HttpMethod.Post, "/api/auth/delete-account")
            { Content = JsonContent.Create(new { password = GoodPassword }) };
        req.Headers.Add("Sec-Fetch-Site", "cross-site");

        Assert.Equal(HttpStatusCode.Forbidden, (await client.SendAsync(req, Ct)).StatusCode);
        Assert.True(await Exists(name));
    }
}
