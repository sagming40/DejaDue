using System.ComponentModel.DataAnnotations;

namespace DejaDue.Api.Accounts;

public record SignupRequest(
    [Required(ErrorMessage = "ID를 입력해 주세요.")]
    [RegularExpression("^[a-z0-9]{4,20}$", ErrorMessage = "ID는 영문 소문자와 숫자 4 ~ 20자로 입력해 주세요.")]
    string UserName,
    [Required(ErrorMessage = "이메일 주소를 입력해 주세요.")]
    [EmailAddress(ErrorMessage = "이메일 형식이 올바르지 않습니다.")]
    [StringLength(256, ErrorMessage = "이메일 주소가 너무 깁니다.")]  // users.email 칸 길이
    string Email,
    [Required(ErrorMessage = "비밀번호를 입력해 주세요.")]
    [StringLength(128, MinimumLength = 15, ErrorMessage = "비밀번호는 15 ~ 128자로 입력해 주세요.")]
    string Password);

public record SignupStatus(bool Open);
