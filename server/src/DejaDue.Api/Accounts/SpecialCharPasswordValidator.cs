using Microsoft.AspNetCore.Identity;

namespace DejaDue.Api.Accounts;

// Identity 기본 검사기 뒤에 하나 더 도는 비밀번호 검사기 ─ ASCII 기호 1자 이상
public class SpecialCharPasswordValidator : IPasswordValidator<AppUser>
{
    public Task<IdentityResult> ValidateAsync(UserManager<AppUser> manager, AppUser user, string? password)
    {
        // '!'(33) ~ '~'(126)는 공백을 뺀 ASCII 출력 글자 ─ 그 중 영문 · 숫자가 아닌 것이 기호
        var hasSpecial = password is not null
            && password.Any(c => c is >= '!' and <= '~' && !char.IsAsciiLetterOrDigit(c));

        return Task.FromResult(hasSpecial
            ? IdentityResult.Success
            : IdentityResult.Failed(new IdentityError
            {
                Code = "PasswordRequiresSpecialChar",  // 3단계에서 이 코드로 password 칸에 붙인다
                Description = "특수문자(!@#$ 등)를 1자 이상 넣어 주세요."
            }));
    }
}
