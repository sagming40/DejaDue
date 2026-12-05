using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using DejaDue.Api.RateLimits;

namespace DejaDue.Api.Accounts;

public static class ChangeEmailEndpoints  // 메일 주소 바꾸기 ─ 요청 · 다시 보내기 · 확정 (0016)
{
    public static RouteGroupBuilder MapChangeEmailEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/email", RequestChange).WithName("RequestEmailChange").RequireRateLimiting(RateLimitPolicies.Account);                    // LOGIN 필요
        group.MapPost("/email/resend", Resend).WithName("ResendEmailChange").RequireRateLimiting(RateLimitPolicies.Account);                    // LOGIN 필요
        group.MapPost("/change-email", Confirm).WithName("ConfirmEmailChange").AllowAnonymous().RequireRateLimiting(RateLimitPolicies.AuthTry);  // LINK는 폰 메일 앱에서 열리는 일이 많다
        return group;
    }

    static async Task<Results<Accepted, ValidationProblem, ProblemHttpResult, UnauthorizedHttpResult>> RequestChange(
        ChangeEmailRequest req,
        ClaimsPrincipal principal,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn,
        MailQueue mail,
        IOptions<AppOptions> app)
    {
        if (await CurrentUser.FindAsync(principal, users, signIn) is not { } user) return TypedResults.Unauthorized();

        // 쿠키만 훔친 사람이 메일을 바꿔 계정을 가져가지 못하게 ─ 비밀번호 바꾸기와 같은 잠금
        var check = await signIn.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: true);
        if (check.IsLockedOut) return AccountProblems.Locked();
        if (!check.Succeeded) return AccountProblems.WrongPassword("password");

        if (users.NormalizeEmail(req.NewEmail) == user.NormalizedEmail)  // 대소문자만 다른 것도 같은 주소
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                { ["newEmail"] = ["현재 사용 중인 메일 주소입니다."] });

        user.PendingEmail = req.NewEmail;  // STAMP는 그대로 ─ 확정 전까지 옛 주소가 그대로다
        if (!(await users.UpdateAsync(user)).Succeeded) return AccountProblems.Changed();

        mail.EnqueueRequested(await AccountMails.ChangeEmailAsync(users, user, app.Value.WebBaseUrl));
        return TypedResults.Accepted((string?)null);
    }

    static async Task<Results<Accepted, UnauthorizedHttpResult>> Resend(
        ClaimsPrincipal principal,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn,
        MailQueue mail,
        IOptions<AppOptions> app)
    {
        if (await CurrentUser.FindAsync(principal, users, signIn) is not { } user) return TypedResults.Unauthorized();

        if (user.PendingEmail is not null)  // 대기 주소가 없으면 보낼 곳이 없다 ─ 응답은 같은 202
            mail.EnqueueRequested(await AccountMails.ChangeEmailAsync(users, user, app.Value.WebBaseUrl));
        return TypedResults.Accepted((string?)null);
    }

    static async Task<Results<NoContent, ProblemHttpResult>> Confirm(
        ChangeEmailConfirmRequest req,
        ClaimsPrincipal principal,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn,
        MailQueue mail)
    {
        if (await AccountLinks.ReadAsync(users, req.UserId, req.Code) is not { } link) return BadLink();
        var user = link.User;
        if (user.PendingEmail is not { } newEmail) return BadLink();  // 이미 썼거나 요청이 없다
        var oldEmail = user.Email!;

        // TOKEN(목적 ChangeEmail:<새 주소>) → 메일 · 확인 처리 · STAMP 변경 ─ 다른 기기는 1분 안에 끊긴다
        var result = await users.ChangeEmailAsync(user, newEmail, link.Token);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == "DuplicateEmail"))  // 그사이 누가 그 주소로 가입했다
                return TypedResults.Problem(statusCode: StatusCodes.Status400BadRequest,
                    title: "다른 계정에서 이미 사용 중인 메일 주소입니다.");
            return BadLink();  // InvalidToken(만료 · 그 뒤 다른 주소를 요청함 · STAMP가 바뀜) · ConcurrencyFailure
        }

        user.PendingEmail = null;
        await users.UpdateAsync(user);  // 실패해도 메일은 이미 바뀌었다 ─ 대기 칸이 남을 뿐

        // LINK를 연 브라우저가 같은 USER로 LOGIN해 있으면 이 기기는 유지
        if (users.GetUserId(principal) == user.Id.ToString())
            await signIn.RefreshSignInAsync(user);

        mail.Enqueue(AccountMails.EmailChanged(oldEmail, user));
        return TypedResults.NoContent();
    }

    static ProblemHttpResult BadLink() => TypedResults.Problem(
        statusCode: StatusCodes.Status400BadRequest,
        title: "메일 변경 링크가 올바르지 않거나 만료되었습니다.");
}

public record ChangeEmailRequest(
    [Required(ErrorMessage = "새 메일 주소를 입력해 주세요.")]
    [EmailAddress(ErrorMessage = "이메일 형식이 올바르지 않습니다.")]
    [StringLength(256, ErrorMessage = "이메일 주소가 너무 깁니다.")]   // pending_email 칸 길이
    string NewEmail,
    [Required(ErrorMessage = "현재 사용 중인 비밀번호를 입력해 주세요.")] string Password);

public record ChangeEmailConfirmRequest(
    [Required(ErrorMessage = "메일 변경 링크가 올바르지 않습니다.")] string UserId,
    [Required(ErrorMessage = "메일 변경 링크가 올바르지 않습니다.")] string Code);
