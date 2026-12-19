using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScooterServiceCRM.Data;
using ScooterServiceCRM.Models;
namespace ScooterServiceCRM.Controllers;

public sealed class DashboardController(CrmDb db) : Controller
{
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Index(CancellationToken token)
    {
        var totals = new DashboardData(
            await db.Clients.CountAsync(token),
            await db.Scooters.CountAsync(x => x.Status == ScooterStatus.InRepair, token),
            await db.ServiceRequests.SumAsync(x => (decimal?)x.Price, token) ?? 0m);
        var recent = await db.ServiceRequests.AsNoTracking().Include(r => r.Scooter)
            .OrderByDescending(r => r.Id).Take(5).ToListAsync(token);
        return View(new DashboardPage(totals, recent));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View();
    }
}

public record DashboardData(int Clients, int InRepair, decimal RequestTotal);
public record DashboardPage(DashboardData Totals, IReadOnlyList<ServiceRequest> Recent);
