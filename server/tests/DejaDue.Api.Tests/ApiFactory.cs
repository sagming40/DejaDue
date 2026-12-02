using DejaDue.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(DejaDue.Api.Tests.ApiFactory))]   // 테스트 전체가 이 팩토리를 공유한다

namespace DejaDue.Api.Tests;

public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:18.7").Build();  // compose와 같은 이미지

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");  // Development가 아니라서 user-secrets(개발 DB)를 읽지 않는다
        builder.UseSetting("ConnectionStrings:Default", _db.GetConnectionString());
        builder.UseDefaultServiceProvider(o =>
        {
            o.ValidateOnBuild = true;       // App이 뜰 때 모든 부품을 미리 조립해 본다 ─ Development처럼
            o.ValidateScopes = true;        // 요청 단위 부품(DbContext)을 오래 사는 부품이 잡으면 오류
        });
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
