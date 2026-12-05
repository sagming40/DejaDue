using System.Text.Json;
using DejaDue.Api;
using DejaDue.Api.Accounts;
using DejaDue.Api.Data;
using DejaDue.Api.Mail;
using DejaDue.Api.RateLimits;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Antiforgery;  // RequireAntiforgeryTokenAttribute · IAntiforgeryValidationFeature

var builder = WebApplication.CreateBuilder(args);

// ── 부품 등록 (DI) ──
builder.Services.AddDbContext<AppDbContext>(o => o
    .UseNpgsql(builder.Configuration.GetConnectionString("Default"))  // 값은 user-secret에서
    .UseSnakeCaseNamingConvention());
builder.Services.AddOpenApi();                             // ENDPOINT를 읽어 OpenAPI 문서를 만든다
builder.Services.AddValidation();                          // 요청 본문의 DataAnnotations를 검사해 400으로
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
{
    // 내장 검증은 칸 이름은 C# 이름(UserName)으로 준다 ─ JSON처럼 camelCase로 맞춘다
    if (ctx.ProblemDetails is HttpValidationProblemDetails v)
    {
        var camel = v.Errors.ToDictionary(e => JsonNamingPolicy.CamelCase.ConvertName(e.Key), e => e.Value);
        v.Errors.Clear();
        foreach (var (key, messages) in camel) v.Errors[key] = messages;
    }
});
builder.Services.AddDataProtection();                      // Token 서명 키 ─ AddIdentityCore는 넣어 주지 않는다
builder.Services.AddIdentityCore<AppUser>(o =>
{
    o.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyz0123456789";
    o.User.RequireUniqueEmail = true;                      // 가입 전에 따로 걸러도, 마지막 안전망
    o.Password.RequiredLength = 15;                        // NIST 800-63B rev4: 15자 이상
    o.Password.RequireDigit = false;
    o.Password.RequireLowercase = false;
    o.Password.RequireUppercase = false;
    o.Password.RequireNonAlphanumeric = false;             // 공백 · 한글도 세는 기본 규칙 대신 아래 검사기로
    o.Lockout.MaxFailedAccessAttempts = 5;                 // 기본 값과 같지만 TEST가 기대는 값이라 적어둔다
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    o.SignIn.RequireConfirmedEmail = false;                // 켜면 틀린 비밀번호로도 "확인 전"이 샌다 ─ LOGIN에서 따로 본다
    o.Tokens.PasswordResetTokenProvider = PasswordResetTokenProviderOptions.ProviderName;  // 재설정 TOKEN은 1시간짜리 공급자로
})
    .AddEntityFrameworkStores<AppDbContext>()              // 사용자를 DbContext 표에 저장
    .AddPasswordValidator<SpecialCharPasswordValidator>()  // 기본 검사기(길이)에 더해 기호
    .AddDefaultTokenProviders()                            // 메일 확인 TOKEN을 만드는 부품 (1 Days)
    .AddTokenProvider<PasswordResetTokenProvider>(PasswordResetTokenProviderOptions.ProviderName)  // 재설정 TOKEN (1 Hours)
    .AddSignInManager();                                   // 비밀번호 확인 · 잠금 · COOKIE 발급 창구
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddApplicationCookie()                                // Identity 앱 쿠키 하나만 ─ 보안 STAMP 검사가 같이 걸린다
    .Configure(o =>
    {
        o.Cookie.SameSite = SameSiteMode.Strict;           // 다른 사이트에서 시작된 요청엔 COOKIE를 붙이지 않는다
        o.Cookie.SecurePolicy = CookieSecurePolicy.Always; // HTTPS로만
    });
builder.Services.Configure<SecurityStampValidatorOptions>(o => o.ValidationInterval = TimeSpan.FromMinutes(1));  // 비밀번호를 바꾸면 다른 기기는 1분 안에 로그아웃 (0014)
builder.Services.AddAuthorization();
builder.Services.Configure<AccountOptions>(builder.Configuration.GetSection("Accounts"));
builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("App"));
builder.Services.Configure<MailOptions>(builder.Configuration.GetSection("Mail"));
builder.Services.AddSingleton<MailQueue>();                // App 전체에 줄 하나
builder.Services.AddSingleton<IMailSender, SmtpMailSender>();
builder.Services.AddHostedService<MailSendingService>();   // App과 같이 뜨는 발송기
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>("db");  // DB가 꺼지면 503
builder.Services.AddAppRateLimits(builder.Configuration);  // 요청 횟수 제한 (0018)

var app = builder.Build();

// ── MIDDLEWARE: 위에서부터 차례로 요청이 지나간다 ──
app.UseExceptionHandler();                   // 맨 앞: 뒤에서 터진 예외를 500 Problem Detail로, 내부 메시지는 숨긴다
app.UseStatusCodePages();                    // 본문 없는 404 등에도 Problem Details 본문을 채운다
app.UseRateLimiter();                        // 인증 뒤에 돈다 ─ 사용자 칸을 나눌 수 있다

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                        // /openapi/v1.json
    app.MapScalarApiReference();             // /scalar ─ 문서 화면
}

// ── ENDPOINT ──
var api = app.MapGroup("/api")               // 모든 API는 /api 아래 (ARCHITECTURE 4장)
    .RequireAuthorization()                  // 기본은 LOGIN 필요 ─ 공개는 ENDPOINT마다 AllowAnonymous
    .DisableCookieRedirect()                 // LOGIN 화면으로 302 대신 401
    .WithMetadata(new RequireAntiforgeryTokenAttribute())  // .NET 11 기본 CSRF 판정을 켠다
    .AddEndpointFilter(async (ctx, next) =>
    {
        // 판정은 기록만 된다 ─ 막는 건 여기서
        var csrf = ctx.HttpContext.Features.Get<IAntiforgeryValidationFeature>();
        if (csrf is { IsValid: false })
            return TypedResults.Problem(statusCode: StatusCodes.Status403Forbidden, title: "허용되지 않은 요청입니다.");
        return await next(ctx);
    });
api.MapHealthChecks("/health").AllowAnonymous();
var auth = api.MapGroup("/auth").WithTags("Auth");  // OpenAPI 태그 → Orval 서비스 하나 (AuthService)
auth.MapSignupEndpoints();                          // /api/auth/signup
auth.MapConfirmEmailEndpoints();                    // /api/auth/confirm-email
auth.MapLoginEndpoints();                           // /api/auth/login · logout · me
auth.MapRecoveryEndpoints();                        // /api/auth/find-id · forgot-password · reset-password
auth.MapPasswordEndpoints();                        // /api/auth/password · logout-others
auth.MapChangeEmailEndpoints();                     // /api/auth/email · email/resend · change-email
auth.MapDeleteAccountEndpoints();                   // /api/auth/delete-account

app.Run();
