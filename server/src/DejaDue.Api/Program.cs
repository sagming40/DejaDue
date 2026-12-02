using DejaDue.Api.Data;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ── 부품 등록 (DI) ──
builder.Services.AddDbContext<AppDbContext>(o => o
    .UseNpgsql(builder.Configuration.GetConnectionString("Default"))  // 값은 user-secret에서
    .UseSnakeCaseNamingConvention());
builder.Services.AddOpenApi();          // ENDPOINT를 읽어 OpenAPI 문서를 만든다
builder.Services.AddProblemDetails();   // 4xx·5xx를 RFC 9457 한 모양으로
builder.Services.AddHealthChecks().AddDbContextCheck<AppDbContext>("db");  // DB가 꺼지면 503

var app = builder.Build();

// ── MIDDLEWARE: 위에서부터 차례로 요청이 지나간다 ──
app.UseExceptionHandler();              // 맨 앞: 뒤에서 터진 예외를 500 Problem Detail로, 내부 메시지는 숨긴다
app.UseStatusCodePages();               // 본문 없는 404 등에도 Problem Details 본문을 채운다

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                   // /openapi/v1.json
    app.MapScalarApiReference();        // /scalar ─ 문서 화면
}

// ── ENDPOINT ──
var api = app.MapGroup("/api");         // 모든 API는 /api 아래 (ARCHITECTURE 4장)
api.MapHealthChecks("/health");

app.Run();
