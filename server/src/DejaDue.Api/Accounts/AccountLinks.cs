using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace DejaDue.Api.Accounts;

public static class AccountLinks                                     // 메일 링크의 code를 만들고 읽는다 ─ 확인 · 재설정이 같이 사용한다
{
    public static string Encode(string token) =>
        WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));  // URL에 넣을 수 있게

    // 틀린 이유(ID 형식 · 존재하지 않는 계정 · 깨진 code)를 가르지 않고 null 하나로
    public static async Task<(AppUser User, string Token)?> ReadAsync(
        UserManager<AppUser> users, string userId, string code)
    {
        if (!Guid.TryParse(userId, out _)) return null;              // FindByIdAsync는 GUID가 아니면 예외

        var user = await users.FindByIdAsync(userId);
        if (user is null) return null;

        try { return (user, Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))); }
        catch (FormatException) { return null; }
    }
}
