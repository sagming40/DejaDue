using System.Net;
using System.Net.Http.Json;
using System.Text;
using DejaDue.Api.Accounts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace DejaDue.Api.Tests;

public class SignupTests(ApiFactory factory)
{
    const string GoodPassword = "correct horse battery!";            // 15자 이상 + 기호
    const string NoSymbolPassword = "correct horse battery staple";  // 길이는 되지만 기호가 없다
    static CancellationToken Ct => TestContext.Current.CancellationToken;

    // 다른 TEST와 동시에 돈다 ─ ID·MAIL을 매번 새로 만든다
    static string NewName() => "u" + Guid.NewGuid().ToString("N")[..12];

    static Task<HttpResponseMessage> Signup(HttpClient client, string userName, string email, string password) =>
        client.PostAsJsonAsync("/api/auth/signup", new { userName, email, password }, Ct);

    async Task<AppUser?> FindUser(string userName)
    {
        using var scope = factory.Services.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>().FindByNameAsync(userName);
    }

    [Fact]
    public async Task Status_is_open()
    {
        var status = await factory.CreateClient().GetFromJsonAsync<SignupStatus>("/api/auth/signup", Ct);
        Assert.True(status!.Open);
    }

    [Fact]
    public async Task New_signup_is_202_and_sends_confirm_link()
    {
        var name  = NewName();
        var email = $"{name}@example.com";

        var res   = await Signup(factory.CreateClient(), name, email, GoodPassword);

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);
        Assert.Null(res.Headers.Location);
        Assert.Empty(await res.Content.ReadAsStringAsync(Ct));

        var user = await FindUser(name);
        Assert.NotNull(user);
        Assert.False(user.EmailConfirmed);

        var mail = await factory.Mail.WaitForAsync(email, "DejaDue 가입 확인", Ct);
        Assert.Contains($"http://web.test/confirm-email?userId={user.Id}&code=", mail.Body);
    }

    [Fact]
    public async Task Existing_email_looks_the_same_and_sends_notice()
    {
        var client = factory.CreateClient();
        var first = NewName();
        Assert.Equal(HttpStatusCode.Accepted, (await Signup(client, first, $"{first}@example.com", GoodPassword)).StatusCode);

        var second = NewName();
        var sameEmail = $"{first.ToUpperInvariant()}@EXAMPLE.COM";  // 대소문자만 다른 같은 메일
        var res = await Signup(client, second, sameEmail, GoodPassword);

        Assert.Equal(HttpStatusCode.Accepted, res.StatusCode);      // 새 가입과 같은 응답
        Assert.Empty(await res.Content.ReadAsStringAsync(Ct));
        Assert.Null(await FindUser(second));                        // 계정은 생기지 않는다

        var mail = await factory.Mail.WaitForAsync(sameEmail, "DejaDue 가입 안내", Ct);
        Assert.Contains("http://web.test/find-id", mail.Body);
    }

    [Fact]
    public async Task Taken_username_is_400_on_userName()
    {
        var client = factory.CreateClient();
        var name = NewName();
        Assert.Equal(HttpStatusCode.Accepted, (await Signup(client, name, $"{name}@example.com", GoodPassword)).StatusCode);

        var res = await Signup(client, name, $"other-{name}@example.com", GoodPassword);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(new[] { "이미 사용 중인 ID입니다." }, problem!.Errors["userName"]);
    }

    [Fact]
    public async Task Weak_password_is_same_400_for_new_and_existing_email()
    {
        var client = factory.CreateClient();
        var first = NewName();
        Assert.Equal(HttpStatusCode.Accepted, (await Signup(client, first, $"{first}@example.com", GoodPassword)).StatusCode);

        var newName = NewName();
        var existingName = NewName();
        var toNew = await Signup(client, newName, $"{newName}@example.com", NoSymbolPassword);
        var toExisting = await Signup(client, existingName, $"{first}@example.com", NoSymbolPassword);  // 이미 가입된 메일

        Assert.Equal(HttpStatusCode.BadRequest, toNew.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, toExisting.StatusCode);
        var a = await toNew.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        var b = await toExisting.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal("password", Assert.Single(a!.Errors).Key);    // 오류 칸은 password 하나
        Assert.Equal("password", Assert.Single(b!.Errors).Key);
        Assert.Equal(a.Errors["password"], b.Errors["password"]);  // traceId는 요청마다 다르다 ─ errors만 비교

        Assert.Null(await FindUser(newName));
        Assert.Null(await FindUser(existingName));
    }

    [Theory]
    [InlineData("{}")]  // 칸이 다 비었다
    [InlineData("""{"userName":"AB","email":"nope","password":"short"}""")]  // 칸마다 형식이 틀렸다
    public async Task Bad_body_is_400_on_each_field(string json)
    {
        var body = new StringContent(json, Encoding.UTF8, "application/json");  // JSON 글자를 그대로 보낸다
        var res = await factory.CreateClient().PostAsync("/api/auth/signup", body, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(Ct);
        Assert.Equal(new[] { "email", "password", "userName" }, problem!.Errors.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Closed_signup_is_403()
    {
        await using var closed = factory.WithWebHostBuilder(b => b.UseSetting("Accounts:SignupOpen", "false"));  // 설정 하나만 바꾼 2번째 앱
        var client = closed.CreateClient();

        var status = await client.GetFromJsonAsync<SignupStatus>("/api/auth/signup", Ct);
        Assert.False(status!.Open);

        var name = NewName();
        var res = await Signup(client, name, $"{name}@example.com", GoodPassword);  // 본문은 맞게 ─ 틀리면 400이 먼저

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
        var problem = await res.Content.ReadFromJsonAsync<ProblemDetails>(Ct);
        Assert.Equal("지금은 가입할 수 없습니다.", problem!.Title);
        Assert.Null(await FindUser(name));
    }
}
