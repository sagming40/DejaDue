using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace DejaDue.Api.Tests;

public static class TestAccounts
{
    public const string GoodPassword = "correct horse battery!";            // 15자 이상 + 기호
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

    // 확인 메일 본문에서 userId·code를 꺼낸다
    public static (string UserId, string Code) ParseLink(string body)
    {
        var link = Regex.Match(body, @"confirm-email\?userId=(?<userId>[^&\s]+)&code=(?<code>\S+)");
        Assert.True(link.Success);
        return (link.Groups["userId"].Value, link.Groups["code"].Value);
    }
}
