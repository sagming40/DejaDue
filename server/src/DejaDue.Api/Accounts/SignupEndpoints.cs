using System.Text;
using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace DejaDue.Api.Accounts;

public static class SignupEndpoints
{
    public static RouteGroupBuilder MapSignupEndpoints(this RouteGroupBuilder group)
    {
        group.MapGet("/signup", GetStatus);   // 화면이 폼을 보일지 안내만 보일지
        group.MapPost("/signup", Signup);
        return group;
    }

    static Ok<SignupStatus> GetStatus(IOptions<AccountOptions> accounts) =>
        TypedResults.Ok(new SignupStatus(accounts.Value.SignupOpen));

    static async Task<Results<Accepted, ValidationProblem, ProblemHttpResult>> Signup(
        SignupRequest req,
        UserManager<AppUser> users,
        MailQueue mail,
        IOptions<AccountOptions> accounts,
        IOptions<AppOptions> app)
    {
        if (!accounts.Value.SignupOpen)
            return TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden, title: "지금은 가입할 수 없습니다.");

        var user = new AppUser { UserName = req.UserName, Email = req.Email };
        var baseUrl = app.Value.WebBaseUrl;

        // 1. 비밀번호 규칙부터 ─ 메일이 있든 없든 같은 400이 나오게
        foreach (var validator in users.PasswordValidators)
        {
            var check = await validator.ValidateAsync(users, user, req.Password);
            if (!check.Succeeded) return Invalid("password", check.Errors);
        }

        // 2. 이미 있는 메일 ─ 받은 것처럼 202, 안내는 그 주소로만
        if (await users.FindByEmailAsync(req.Email) is not null)
        {
            users.PasswordHasher.HashPassword(user, req.Password);  // 새 가입과 응답 시간을 맞추는 더미 해시
            mail.Enqueue(AlreadyRegisteredMail(req.Email, baseUrl));
            return TypedResults.Accepted((string?)null);            // Location 없는 202
        }

        // 3. 계정 만들기
        var created = await users.CreateAsync(user, req.Password);
        if (!created.Succeeded)
        {
            if (created.Errors.Any(e => e.Code == "DuplicateEmail"))  // 2와 3 사이에 같은 메일이 먼저 가입
            {
                mail.Enqueue(AlreadyRegisteredMail(req.Email, baseUrl));
                return TypedResults.Accepted((string?)null);
            }
            if (created.Errors.Any(e => e.Code == "DuplicateUserName"))
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    { ["userName"] = ["이미 사용 중인 ID입니다."] });
            return Invalid("", created.Errors);                       // 여기까지 올 일은 없어야 한다
        }

        // 4. 확인 메일
        var token = await users.GenerateEmailConfirmationTokenAsync(user);
        var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        mail.Enqueue(ConfirmMail(req.Email, $"{baseUrl}/confirm-email?userId={user.Id}&code={code}"));
        return TypedResults.Accepted((string?)null);
    }

    static ValidationProblem Invalid(string field, IEnumerable<IdentityError> errors) =>
        TypedResults.ValidationProblem(new Dictionary<string, string[]>
            { [field] = errors.Select(e => e.Description).ToArray() });

    static OutgoingMail ConfirmMail(string to, string link) => new(to, "DejaDue 가입 확인",
        $"""
        아래 링크를 열어 메일 주소를 확인해 주세요.
        {link}

        가입 시도를 한 적이 없으면 이 메일은 무시하셔도 됩니다.
        """);

    static OutgoingMail AlreadyRegisteredMail(string to, string baseUrl) => new(to, "DejaDue 가입 안내",
        $"""
        이 메일 주소는 이미 가입되어 있습니다.
        ID가 기억나지 않을 경우, ID 찾기를 이용해 주세요.
        {baseUrl}/find-id

        가입 시도를 한 적이 없으면 이 메일은 무시하셔도 됩니다.
        """);
}
