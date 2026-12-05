using Microsoft.AspNetCore.Identity;

namespace DejaDue.Api.Accounts;

public class AppUser : IdentityUser<Guid>   // KEY를 STRING 대신 UUID로
{
    public string? PendingEmail { get; set; }  // 바꾸는 중인 새 메일 ─ 확정하면 null (0016)
}
