using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace DejaDue.Api.Accounts;

// 재설정 링크만 1시간 ─ 기본 공급자는 이름 없는 OPTION을 공유하기 때문에 따로 둔다 (0015)
public class PasswordResetTokenProvider(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<PasswordResetTokenProviderOptions> options,
    ILogger<DataProtectorTokenProvider<AppUser>> logger)
    : DataProtectorTokenProvider<AppUser>(dataProtectionProvider, options, logger);   // IOptions는 out(공변)이라 그대로 넘어간다

public class PasswordResetTokenProviderOptions : DataProtectionTokenProviderOptions
{
    public const string ProviderName = "PasswordReset";

    public PasswordResetTokenProviderOptions()
    {
        Name = ProviderName;                                                           // 보호 목적이 갈려 CONFIRM TOKEN과 섞이지 않는다
        TokenLifespan = TimeSpan.FromHours(1);
    }
}
