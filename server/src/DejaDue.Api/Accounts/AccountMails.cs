using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Identity;

namespace DejaDue.Api.Accounts;

public static class AccountMails  // 계정 메일 ─ 가입 확인 · ID 안내 · 비밀번호 재설정 · 비밀번호 변경 안내
{
    public static async Task<OutgoingMail> ConfirmAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var link = await ConfirmLinkAsync(users, user, baseUrl);
        return new(user.Email!, "DejaDue 가입 확인",
        $"""
        아래 링크를 열어 메일 주소를 확인해 주세요.
        {link}

        가입 시도를 한 적이 없으시다면 이 메일을 무시해 주세요.
        """);
    }

    // 확인 전 계정이면 확인 링크를 같이 넣는다 (0015)
    public static async Task<OutgoingMail> FindIdAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var confirm = user.EmailConfirmed ? "" :
            $"""

            메일 확인이 아직 끝나지 않았습니다. 로그인하기 전, 아래 링크를 열어 확인해 주세요.
            {await ConfirmLinkAsync(users, user, baseUrl)}

            """;
        return new(user.Email!, "DejaDue ID 안내",
        $"""
        가입하신 ID는 {user.UserName}입니다.
        {confirm}
        로그인: {baseUrl}/login

        ID 찾기를 요청한 적이 없으시다면 이 메일을 무시해 주세요.
        """);
    }

    public static async Task<OutgoingMail> ResetAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var token = await users.GeneratePasswordResetTokenAsync(user);  // ①에서 등록한 1시간짜리 공급자가 만든다
        var link = $"{baseUrl}/reset-password?userId={user.Id}&code={AccountLinks.Encode(token)}";
        return new(user.Email!, "DejaDue 비밀번호 재설정",
        $"""
        아래 링크를 열어 새 비밀번호를 정해 주세요. 링크는 1시간 동안 사용 가능합니다.
        {link}

        비밀번호 찾기를 요청한 적이 없으시다면 이 메일을 무시해 주세요. 비밀번호는 변경되지 않습니다.
        """);
    }

    public static OutgoingMail PasswordChanged(AppUser user, string baseUrl) => new(user.Email!, "DejaDue 비밀번호 변경 안내",
        $"""
        {user.UserName} 계정의 비밀번호가 바뀌었습니다. 다른 기기의 로그인은 1분 안에 끊어집니다.

        직접 바꾸지 않으셨다면 아래 링크에서 비밀번호를 재설정해 주세요.
        {baseUrl}/forgot-password
        """);

    static async Task<string> ConfirmLinkAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var token = await users.GenerateEmailConfirmationTokenAsync(user);
        return $"{baseUrl}/confirm-email?userId={user.Id}&code={AccountLinks.Encode(token)}";
    }
}
