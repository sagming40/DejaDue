using DejaDue.Api.Data;
using DejaDue.Api.Mail;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;                        // ConfigureTestServices
using Microsoft.Extensions.DependencyInjection.Extensions;  // RemoveAll
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(DejaDue.Api.Tests.ApiFactory))]   // 테스트 전체가 이 팩토리를 공유한다

namespace DejaDue.Api.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:18.7").Build();  // compose와 같은 이미지

    public FakeMailSender Mail { get; } = new();  // TEST가 보낸 메일을 꺼내 보는 곳
    // Secure COOKIE는 https로만 돌려보낸다 ─ 테스트 client도 https로
    public ApiFactory() => ClientOptions.BaseAddress = new Uri("https://localhost");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");  // Development가 아니라서 user-secrets(개발 DB)를 읽지 않는다
        builder.UseSetting("ConnectionStrings:Default", _db.GetConnectionString());
        builder.UseSetting("Accounts:SignupOpen", "true");        // appsettings.json은 false(운영 기본)
        builder.UseSetting("App:WebBaseUrl", "http://web.test");  // 메일 링크 앞부분
        builder.ConfigureTestServices(s =>                        // Program.cs 등록이 끝난 뒤에 덮어쓴다
        {
            s.RemoveAll<IMailSender>();
            s.AddSingleton<IMailSender>(Mail);
        });
        builder.UseDefaultServiceProvider(o =>
        {
            o.ValidateOnBuild = true;       // App이 뜰 때 모든 부품을 미리 조립해 본다 ─ Development처럼
            o.ValidateScopes = true;        // 요청 단위 부품(DbContext)을 오래 사는 부품이 잡으면 오류
        });
        foreach (var policy in new[] { "AuthMail", "AuthTry", "Account", "Recipient" })  // 테스트는 IP가 비어 한 칸을 같이 쓴다 ─ 넉넉히
            builder.UseSetting($"RateLimits:{policy}:Limit", "100000");
        builder.UseSetting("RateLimits:Recipient:PerDay", "100000");  // 같은 주소로 여러 통 받는 테스트(다시 보내기 등)가 있다
    }

    public async ValueTask InitializeAsync()
    {
        await _db.StartAsync();
        using var scope = Services.CreateScope(); // DbContext는 요청 단위 부품이라 범위를 만들어 꺼낸다
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _db.DisposeAsync();
    }
}
