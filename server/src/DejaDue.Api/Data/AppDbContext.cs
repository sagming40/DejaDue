using DejaDue.Api.Accounts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DejaDue.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityUserContext<AppUser, Guid>(options)   // 역할 표 없이 사용자 쪽 Identity 표만
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);    // Identity가 표 · 인덱스를 먼저 정의한다 ─ 이걸 먼저 호출해야 아래가 덮어쓴다.
        builder.Entity<AppUser>(u =>
        {
            u.ToTable("users");
            u.HasIndex(x => x.NormalizedUserName).HasDatabaseName("ux_users_normalized_user_name");
            u.HasIndex(x => x.NormalizedEmail).IsUnique().HasDatabaseName("ux_users_normalized_email");  // Identity 기본은 유일이 아니다 ─ 동시 가입 막기
            u.Property(x => x.PendingEmail).HasMaxLength(256);  // Email 칸과 같은 길이
        });
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
    }
}
