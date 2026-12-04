using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace DejaDue.Api.Accounts;

public static class LoginEndpoints
{
    public static RouteGroupBuilder MapLoginEndpoints(this RouteGroupBuilder group)
    {
        group.MapPost("/login", Login).AllowAnonymous();
        group.MapPost("/logout", Logout).AllowAnonymous();             // COOKIE가 없어도 같은 204
        group.MapGet("/me", Me);                                       // 묶음 기본값: LOGIN 필요 ─ 없으면 401
        return group;
    }

    static async Task<Results<NoContent, ProblemHttpResult>> Login(
        LoginRequest req,
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn)
    {
        var user = await users.FindByNameAsync(req.UserName);
        if (user is null) return WrongCredentials();                   // 없는 ID와 틀린 비밀번호는 같은 400

        // 잠금 → 비밀번호 순으로 본다 ─ 5번째 실패에서 바로 LockedOut
        var check = await signIn.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: true);
        if (check.IsLockedOut)
            return TypedResults.Problem(statusCode: StatusCodes.Status429TooManyRequests,
                title: "로그인 시도가 너무 많습니다. 5분 뒤에 다시 시도해 주세요.");
        if (!check.Succeeded) return WrongCredentials();

        // 비밀번호를 맞힌 사람에게만 "확인 전"을 알려 준다
        if (!user.EmailConfirmed)
            return TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden, title: "메일 확인이 필요합니다.");

        await signIn.SignInAsync(user, isPersistent: req.RememberMe);  // false면 BROWSER를 닫을 때 사라지는 COOKIE
        return TypedResults.NoContent();
    }

    static ProblemHttpResult WrongCredentials() => TypedResults.Problem(
        statusCode: StatusCodes.Status400BadRequest,
        title: "ID 또는 비밀번호가 올바르지 않습니다.");

    static async Task<NoContent> Logout(SignInManager<AppUser> signIn)
    {
        await signIn.SignOutAsync();                                  // COOKIE를 지우라는 Set-Cookie
        return TypedResults.NoContent();
    }

    static async Task<Results<Ok<MeResponse>, UnauthorizedHttpResult>> Me(
        ClaimsPrincipal principal,                                    // COOKIE에서 풀어낸 USER ─ PARAMETER로 바로 받는다
        UserManager<AppUser> users,
        SignInManager<AppUser> signIn)
    {
        var user = await users.GetUserAsync(principal);
        if (user is null)                                             // COOKIE는 살아 있는데 계정이 지워졌다
        {
            await signIn.SignOutAsync();
            return TypedResults.Unauthorized();
        }
        return TypedResults.Ok(new MeResponse(user.UserName!, user.Email!));
    }
}

public record LoginRequest(
    [Required(ErrorMessage = "ID를 입력해 주세요.")] string UserName,
    [Required(ErrorMessage = "비밀번호를 입력해 주세요.")] string Password,
    bool RememberMe);

public record MeResponse(string UserName, string Email);
