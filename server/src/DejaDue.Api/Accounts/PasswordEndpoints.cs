using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using DejaDue.Api.RateLimits;

namespace DejaDue.Api.Accounts;

public static class PasswordEndpoints  // 비밀번호 바꾸기 · 다른 기기 로그아웃 (0016) ─ 묶음 기본값대로 LOGIN 필요
{
    public static RouteGroupBuilder MapPasswordEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/password", ChangePassword).WithName("ChangePassword").RequireRateLimiting(RateLimitPolicies.Account);
        group.MapPost("/logout-others", LogoutOthers).WithName("LogoutOthers").RequireRateLimiting(RateLimitPolicies.Account);
        return group;
    }

    static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult, UnauthorizedHttpResult>> ChangePassword(
        ChangePasswordRequest req,
        ClaimsPrincipal principal,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn,
        MailQueue mail,
        IOptions<AppOptions> app)
    {
        if (await CurrentUser.FindAsync(principal, users, signIn) is not { } user) return TypedResults.Unauthorized();

        // ChangePasswordAsync는 실패 횟수를 안 센다 ─ 로그인과 같은 잠금으로 먼저 확인
        var check = await signIn.CheckPasswordSignInAsync(user, req.CurrentPassword, lockoutOnFailure: true);
        if (check.IsLockedOut) return AccountProblems.Locked();
        if (!check.Succeeded) return AccountProblems.WrongPassword("currentPassword");

        var result = await users.ChangePasswordAsync(user, req.CurrentPassword, req.NewPassword);  // 규칙 → 해시 · STAMP 변경
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code is "ConcurrencyFailure" or "PasswordMismatch"))  // 그사이 다른 기기에서 바뀌었다
                return AccountProblems.Changed();
            return TypedResults.ValidationProblem(new Dictionary<string, string[]>
                { ["newPassword"] = result.Errors.Select(e => e.Description).ToArray() });
        }

        await signIn.RefreshSignInAsync(user);  // 새 STAMP로 이 기기 COOKIE를 다시 ─ 다른 기기는 1분 안에 끊긴다
        mail.Enqueue(AccountMails.PasswordChanged(user, app.Value.WebBaseUrl));
        return TypedResults.NoContent();
    }

    static async Task<Results<NoContent, ProblemHttpResult, UnauthorizedHttpResult>> LogoutOthers(
        ClaimsPrincipal principal,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn)
    {
        if (await CurrentUser.FindAsync(principal, users, signIn) is not { } user) return TypedResults.Unauthorized();

        var result = await users.UpdateSecurityStampAsync(user);  // 아직 안 쓴 메일 LINK도 같이 무효 (0016)
        if (!result.Succeeded) return AccountProblems.Changed();

        await signIn.RefreshSignInAsync(user);
        return TypedResults.NoContent();
    }
}

public record ChangePasswordRequest(
    [Required(ErrorMessage = "현재 사용 중인 비밀번호를 입력해 주세요.")] string CurrentPassword,
    [Required(ErrorMessage = "새 비밀번호를 입력해 주세요.")]
    [StringLength(128, MinimumLength = 12, ErrorMessage = "비밀번호는 12 ~ 128자로 입력해 주세요.")]
    string NewPassword);
