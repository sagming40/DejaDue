using System.Net;
using DejaDue.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DejaDue.Api.Tests;

public class HealthTests(ApiFactory factory)  // AssemblyFixture가 생성자로 넣어준다
{
    [Fact]
    public async Task Health_is_200_when_db_is_up()
    {
        var client = factory.CreateClient();
        var res = await client.GetAsync("/api/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        Assert.Equal("Healthy", await res.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Tests_use_container_db_with_all_migrations()
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        Assert.DoesNotContain("Port=5442", db.Database.GetConnectionString());  // 개발 DB가 아니다
        Assert.Empty(await db.Database.GetPendingMigrationsAsync(TestContext.Current.CancellationToken));
    }
}
