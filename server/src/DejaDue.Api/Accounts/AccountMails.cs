using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Identity;

namespace DejaDue.Api.Accounts;

public static class AccountMails  // 계정 메일 ─ 가입 확인 · ID 안내 · 비밀번호 재설정 · 변경 안내
{
    public static async Task<OutgoingMail> ConfirmAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var link = await ConfirmLinkAsync(users, user, baseUrl);
        return new(user.Email!, "DejaDue 가입 확인",
        $"""
        아래 링크를 열어 메일 주소를 확인해 주세요.
        {link}

        가입 시도를 한 적이 없다면 이 메일을 무시해 주세요.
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
        가입한 ID는 {user.UserName}입니다.
        {confirm}
        로그인: {baseUrl}/login

        ID 찾기를 요청한 적이 없다면 이 메일을 무시해 주세요.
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

        비밀번호 찾기를 요청한 적이 없다면 이 메일을 무시해 주세요. 비밀번호는 변경되지 않습니다.
        """);
    }

    public static OutgoingMail PasswordChanged(AppUser user, string baseUrl) => new(user.Email!, "DejaDue 비밀번호 변경 안내",
        $"""
        {user.UserName} 계정의 비밀번호가 변경되었습니다. 다른 기기에 로그인되어 있던 계정은 1분 내에 로그아웃됩니다.

        직접 변경하지 않았다면 아래 링크에서 비밀번호를 재설정해 주세요.
        {baseUrl}/forgot-password
        """);

    // 새 주소(PendingEmail)로 ─ 다른 계정이 쓰는 주소면 LINK 대신 안내 (응답은 가입처럼 같은 202, 0016)
    public static async Task<OutgoingMail> ChangeEmailAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var to = user.PendingEmail!;
        if (await users.FindByEmailAsync(to) is not null)
            return new(to, "DejaDue 메일 주소 변경 안내",
            $"""
            이 메일 주소는 이미 다른 DejaDue 계정에서 사용중입니다. 변경할 수 없습니다.

            메일 주소 변경을 요청한 적이 없다면 이 메일을 무시해 주세요.
            """);

        var token = await users.GenerateChangeEmailTokenAsync(user, to);  // 목적 "ChangeEmail:" + 새 주소
        var link = $"{baseUrl}/change-email?userId={user.Id}&code={AccountLinks.Encode(token)}";
        return new(to, "DejaDue 새 메일 주소 확인",
        $"""
        아래 링크를 열어 새 메일 주소를 확인해 주세요. 확인 후 로그인 메일이 해당 주소로 변경됩니다.
        {link}

        메일 주소 변경을 요청한 적이 없다면 이 메일을 무시해 주세요.
        """);
    }

    // 옛 주소로 ─ 바뀐 뒤엔 이 주소로 계정을 되찾을 수 없어서 마지막으로 알린다 (0016)
    public static OutgoingMail EmailChanged(string oldEmail, AppUser user) => new(oldEmail, "DejaDue 메일 주소 변경 완료 안내",
        $"""
        {user.UserName} 계정의 로그인 메일이 {user.Email}(으)로 변경되었습니다. 다른 기기에 로그인되어 있던 계정은 1분 내에 로그아웃됩니다.

        직접 변경하지 않았다면 계정이 도용되었을 수 있습니다. 변경된 뒤에는 해당 주소로 ID/비밀번호 찾기를 할 수 없습니다.
        """);

    // 지운 뒤라 user가 없다 ─ 주소 · ID를 따로 받는다. 도용으로 지워졌을 때 주인이 알 길 (0017)
    public static OutgoingMail AccountDeleted(string email, string userName) => new(email, "DejaDue 탈퇴 완료 안내",
        $"""
        {userName} 계정의 탈퇴가 완료되었습니다. 저장된 구독 · 결제 기록 · 설정이 모두 삭제되었으며 복구할 수 없습니다.

        직접 탈퇴하지 않았다면 비밀번호가 유출되었을 수 있습니다. 동일한 비밀번호를 사용하는 다른 서비스가 있다면 해당 비밀번호도 변경할 것을 권장합니다.
        """);

    static async Task<string> ConfirmLinkAsync(UserManager<AppUser> users, AppUser user, string baseUrl)
    {
        var token = await users.GenerateEmailConfirmationTokenAsync(user);
        return $"{baseUrl}/confirm-email?userId={user.Id}&code={AccountLinks.Encode(token)}";
    }
}
