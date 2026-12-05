using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using DejaDue.Api.RateLimits;

namespace DejaDue.Api.Accounts;

public static class DeleteAccountEndpoints  // 탈퇴 (0017) ─ 묶음 기본값대로 LOGIN 필요
{
    public static RouteGroupBuilder MapDeleteAccountEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/delete-account", DeleteAccount).WithName("DeleteAccount").RequireRateLimiting(RateLimitPolicies.Account);  // DELETE가 아니라 POST ─ 본문에 비밀번호
        return group;
    }

    static async Task<Results<NoContent, ValidationProblem, ProblemHttpResult, UnauthorizedHttpResult>> DeleteAccount(
        DeleteAccountRequest req,
        ClaimsPrincipal principal,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn,
        MailQueue mail)
    {
        if (await CurrentUser.FindAsync(principal, users, signIn) is not { } user) return TypedResults.Unauthorized();

        var check = await signIn.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: true);  // 0016과 같은 잠금
        if (check.IsLockedOut) return AccountProblems.Locked();
        if (!check.Succeeded) return AccountProblems.WrongPassword("password");

        var (email, name) = (user.Email!, user.UserName!);  // 지운 뒤엔 못 읽는다 ─ 메일에 쓸 값을 먼저
        var result = await users.DeleteAsync(user);          // users 행 삭제 → 나머지 표는 DB cascade
        if (!result.Succeeded) return AccountProblems.Changed();  // 그사이 다른 기기에서 바뀜(ConcurrencyStamp)

        await signIn.SignOutAsync();  // 이 기기 COOKIE ─ 다른 기기는 STAMP 검사에서 사용자를 못 찾아 끊긴다
        mail.Enqueue(AccountMails.AccountDeleted(email, name));
        return TypedResults.NoContent();
    }
}

public record DeleteAccountRequest(
    [Required(ErrorMessage = "현재 사용 중인 비밀번호를 입력해 주세요.")] string Password);
