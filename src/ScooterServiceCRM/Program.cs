using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using ScooterServiceCRM.Data;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Scooter")
    ?? throw new InvalidOperationException("Налаштуйте ConnectionStrings__Scooter.");
builder.Services.AddDbContext<CrmDb>(o => o.UseSqlServer(connection,
    sql => sql.EnableRetryOnFailure()));
builder.Services.AddControllersWithViews();
builder.Services.AddHealthChecks().AddCheck<SqlReadiness>("sql-server");

var app = builder.Build();
if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Dashboard/Error");
app.UseStaticFiles();
app.UseRouting();
app.MapHealthChecks("/health/ready", new HealthCheckOptions());
app.MapControllerRoute("default", "{controller=Dashboard}/{action=Index}/{id:int?}");
app.Run();

sealed class SqlReadiness(IServiceScopeFactory scopes) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken token)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<CrmDb>();
        return await db.Database.CanConnectAsync(token) ? HealthCheckResult.Healthy() : HealthCheckResult.Unhealthy();
    }
}
