using System.ComponentModel.DataAnnotations;
using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using DejaDue.Api.RateLimits;

namespace DejaDue.Api.Accounts;

public static class RecoveryEndpoints  // ID 찾기 · 비밀번호 찾기 · 재설정 (0015)
{
    public static RouteGroupBuilder MapRecoveryEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/find-id", FindId).WithName("FindId").AllowAnonymous().RequireRateLimiting(RateLimitPolicies.AuthMail);
        group.MapPost("/forgot-password", ForgotPassword).WithName("ForgotPassword").AllowAnonymous().RequireRateLimiting(RateLimitPolicies.AuthMail);
        group.MapPost("/reset-password", ResetPassword).WithName("ResetPassword").AllowAnonymous().RequireRateLimiting(RateLimitPolicies.AuthTry);  // LINK는 화면을 열고, 재설정은 화면이 POST로
        return group;
    }

    // 계정이 있든 없든 같은 202 ─ 메일 가입 여부가 새지 않게
    static async Task<Accepted> FindId(
        RecoveryRequest req,
        UserManager<AppUser> users,
        MailQueue mail,
        IOptions<AppOptions> app)
    {
        var user = await users.FindByEmailAsync(req.Email);
        if (user is not null)  // 확인 전이어도 보낸다 (0015)
            mail.EnqueueRequested(await AccountMails.FindIdAsync(users, user, app.Value.WebBaseUrl));
        return TypedResults.Accepted((string?)null);
    }

    static async Task<Accepted> ForgotPassword(
        RecoveryRequest req,
        UserManager<AppUser> users,
        MailQueue mail,
        IOptions<AppOptions> app)
    {
        var user = await users.FindByEmailAsync(req.Email);
        if (user is not null)
            mail.EnqueueRequested(await AccountMails.ResetAsync(users, user, app.Value.WebBaseUrl));
        return TypedResults.Accepted((string?)null);
    }

    static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult>> ResetPassword(
        ResetPasswordRequest req,
        UserManager<AppUser> users)
    {
        if (await AccountLinks.ReadAsync(users, req.UserId, req.Code) is not { } link) return BadLink();

        // TOKEN → 비밀번호 규칙 → STAMP 변경 순 → 성공하면 이 LINK · 그 전 LINK 무효, 다른 기기는 1분 안에 로그아웃
        var result = await users.ResetPasswordAsync(link.User, link.Token, req.NewPassword);
        if (!result.Succeeded)
        {
            // 규칙 위반만 칸 오류 ─ STAMP가 그대로라 같은 LINK를 재사용할 수 있다
            if (result.Errors.All(e => e.Code.StartsWith("Password")))
                return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                    { ["newPassword"] = result.Errors.Select(e => e.Description).ToArray() });

            return BadLink();  // InvalidToken(틀림 · 만료 · 이미 씀) · ConcurrencyFailure(같은 LINK 동시 사용)
        }

        // 메일함 주인임이 증명되었다 ─ 잠금을 풀고 확인 처리 (0015)
        link.User.AccessFailedCount = 0;
        link.User.LockoutEnd = null;
        link.User.EmailConfirmed = true;
        await users.UpdateAsync(link.User);  // 실패해도 비밀번호는 이미 바뀌었다 ─ 잠금은 길어야 5분
        return TypedResults.NoContent();
    }

    static ProblemHttpResult BadLink() => TypedResults.Problem(
        statusCode: StatusCodes.Status400BadRequest,
        title: "재설정 링크가 올바르지 않거나 만료되었습니다.");
}

public record RecoveryRequest(  // find-id · forgot-password가 같이 쓴다
    [Required(ErrorMessage = "이메일 주소를 입력해 주세요.")]
    [EmailAddress(ErrorMessage = "이메일 형식이 올바르지 않습니다.")]
    string Email);

public record ResetPasswordRequest(
    [Required(ErrorMessage = "재설정 링크가 올바르지 않습니다.")] string UserId,
    [Required(ErrorMessage = "재설정 링크가 올바르지 않습니다.")] string Code,
    [Required(ErrorMessage = "비밀번호를 입력해 주세요.")]
    [StringLength(128, MinimumLength = 15, ErrorMessage = "비밀번호는 15 ~ 128자로 입력해 주세요.")]
    string NewPassword);
