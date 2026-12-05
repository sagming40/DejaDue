using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using DejaDue.Api.Mail;
using DejaDue.Api.RateLimits;

namespace DejaDue.Api.Accounts;

public static class ConfirmEmailEndpoints
{
    public static RouteGroupBuilder MapConfirmEmailEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/confirm-email", ConfirmEmail).WithName("ConfirmEmail").AllowAnonymous().RequireRateLimiting(RateLimitPolicies.AuthTry);   // LINK는 화면을 열고, 확인은 화면이 POST로
        group.MapPost("/confirm-email/resend", Resend).WithName("ResendConfirmEmail").AllowAnonymous().RequireRateLimiting(RateLimitPolicies.AuthMail);  // 가입 직후 · LOGIN 화면에서
        return group;
    }

    static async Task<Results<NoContent, ProblemHttpResult>> ConfirmEmail(
        ConfirmEmailRequest req,
        UserManager<AppUser> users)
    {
        // 틀린 이유(ID 형식 · 없는 계정 · 깨진 code · 만료)를 가르지 않고 1가지 400으로
        if (await AccountLinks.ReadAsync(users, req.UserId, req.Code) is not { } link) return BadLink();  // null이 아니면 꺼내서 link로

        var result = await users.ConfirmEmailAsync(link.User, link.Token);  // STAMP를 바꾸지 않아서 동일한 LINK를 다시 눌러도 성공
        return result.Succeeded ? TypedResults.NoContent() : BadLink();
    }

    static ProblemHttpResult BadLink() => TypedResults.Problem(
        statusCode: StatusCodes.Status400BadRequest,
        title: "확인 링크가 올바르지 않거나 만료되었습니다.");

    static async Task<Accepted> Resend(
        ResendConfirmationRequest req,
        UserManager<AppUser> users,
        MailQueue mail,
        IOptions<AppOptions> app)
    {
        var user = await users.FindByNameAsync(req.UserName);
        if (user is { EmailConfirmed: false })  // null이 아니고 확인 전일 때만 ─ 나머지는 보내지 않고 같은 202
            mail.EnqueueRequested(await AccountMails.ConfirmAsync(users, user, app.Value.WebBaseUrl));
        return TypedResults.Accepted((string?)null);
    }
}

public record ConfirmEmailRequest(
    [Required(ErrorMessage = "확인 링크가 올바르지 않습니다.")] string UserId,
    [Required(ErrorMessage = "확인 링크가 올바르지 않습니다.")] string Code);

public record ResendConfirmationRequest(
    [Required(ErrorMessage = "ID를 입력해 주세요.")] string UserName);
