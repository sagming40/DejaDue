using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace DejaDue.Api.Accounts;

public static class CurrentUser
{
    // COOKIE의 USER ─ COOKIE는 살아 있는데 계정이 지워졌으면(STAMP 검사 1분 사이) COOKIE를 지우고 null
    public static async Task<AppUser?> FindAsync(ClaimsPrincipal principal, UserManager<AppUser> users, SignInManager<AppUser> signIn)
    {
        var user = await users.GetUserAsync(principal);
        if (user is null) await signIn.SignOutAsync();
        return user;
    }
}
