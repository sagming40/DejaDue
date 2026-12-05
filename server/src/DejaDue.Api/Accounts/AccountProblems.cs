using Microsoft.AspNetCore.Http.HttpResults;

namespace DejaDue.Api.Accounts;

public static class AccountProblems  // 계정 엔드포인트가 같이 쓰는 오류 응답
{
    // 로그인 · 비밀번호 바꾸기 · 메일 바꾸기가 같은 잠금을 쓴다 (0016)
    public static ProblemHttpResult Locked() => TypedResults.Problem(
        statusCode: StatusCodes.Status429TooManyRequests,
        title: "로그인 시도가 너무 많습니다. 5분 뒤에 다시 시도해 주세요.");

    public static ValidationProblem WrongPassword(string field) => TypedResults.ValidationProblem(
        new Dictionary<string, string[]> { [field] = ["지금 비밀번호가 올바르지 않습니다."] });

    public static ProblemHttpResult Changed() => TypedResults.Problem(
        statusCode: StatusCodes.Status409Conflict,
        title: "계정 정보가 그사이 바뀌었습니다. 다시 시도해 주세요.");
}
