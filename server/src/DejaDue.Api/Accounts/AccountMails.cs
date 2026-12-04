using System.Text;
using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace DejaDue.Api.Accounts;

public static class AccountMails  // 가입 · 다시 보내기가 동일한 확인 메일을 사용한다
{
    public static async Task<OutgoingMail> ConfirmAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var token = await users.GenerateEmailConfirmationTokenAsync(user);
        var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));  // URL에 넣을 수 있게
        var link = $"{baseUrl}/confirm-email?userId={user.Id}&code={code}";
        return new(user.Email!, "DejaDue 가입 확인",
        $"""
        아래 링크를 열어 메일 주소를 확인해 주세요.
        {link}

        가입 시도를 한 적이 없으면 이 메일은 무시하셔도 됩니다.
        """);
    }
}
