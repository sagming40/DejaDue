using System.Text.Json;
using DejaDue.Api;
using DejaDue.Api.Accounts;
using DejaDue.Api.Data;
using DejaDue.Api.Mail;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Identity;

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
})
    .AddEntityFrameworkStores<AppDbContext>()              // 사용자를 DbContext 표에 저장
    .AddPasswordValidator<SpecialCharPasswordValidator>()  // 기본 검사기(길이)에 더해 기호
    .AddDefaultTokenProviders();                           // 메일 확인 · 재설정 토큰을 만드는 부품
builder.Services.Configure<AccountOptions>(builder.Configuration.GetSection("Accounts"));
builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("App"));
builder.Services.Configure<MailOptions>(builder.Configuration.GetSection("Mail"));
builder.Services.AddSingleton<MailQueue>();                // App 전체에 줄 하나
builder.Services.AddSingleton<IMailSender, SmtpMailSender>();
builder.Services.AddHostedService<MailSendingService>();   // App과 같이 뜨는 발송기
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>("db");  // DB가 꺼지면 503

var app = builder.Build();

// ── MIDDLEWARE: 위에서부터 차례로 요청이 지나간다 ──
app.UseExceptionHandler();                   // 맨 앞: 뒤에서 터진 예외를 500 Problem Detail로, 내부 메시지는 숨긴다
app.UseStatusCodePages();                    // 본문 없는 404 등에도 Problem Details 본문을 채운다

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                        // /openapi/v1.json
    app.MapScalarApiReference();             // /scalar ─ 문서 화면
}

// ── ENDPOINT ──
var api = app.MapGroup("/api");              // 모든 API는 /api 아래 (ARCHITECTURE 4장)
api.MapHealthChecks("/health");
var auth = api.MapGroup("/auth");
auth.MapSignupEndpoints();                   // /api/auth/signup
auth.MapConfirmEmailEndpoints();             // /api/auth/confirm-email

app.Run();
