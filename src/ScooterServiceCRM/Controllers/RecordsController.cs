using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ScooterServiceCRM.Data;
using ScooterServiceCRM.Models;

namespace ScooterServiceCRM.Controllers;

[AutoValidateAntiforgeryToken]
public abstract class RecordsController<T>(CrmDb db) : Controller where T : class, IRecord, new()
{
    protected CrmDb Db { get; } = db;
    protected DbSet<T> Set => Db.Set<T>();
    protected abstract string Section { get; }
    protected abstract string NewTitle { get; }
    protected virtual IQueryable<T> Records => Set;
    protected virtual Task PrepareForm(CancellationToken token) => Task.CompletedTask;
    protected virtual Task Validate(T input, int id, CancellationToken token) => Task.CompletedTask;
    protected abstract void Copy(T source, T dest);

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken token) => Page("Index",
        await Records.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync(token));

    [HttpGet]
    public async Task<IActionResult> Details(int id, CancellationToken token)
    {
        var row = await Records.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, token);
        return row is null ? NotFound() : Page("Details", row);
    }

    [HttpGet]
    public Task<IActionResult> Create(CancellationToken token) => Form(new T(), 0, token);

    [HttpPost, ActionName(nameof(Create))]
    public Task<IActionResult> CreatePost(T input, CancellationToken token) => Save(input, 0, token);

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken token)
    {
        var row = await Set.FindAsync([id], token);
        return row is null ? NotFound() : await Form(row, id, token);
    }

    [HttpPost, ActionName(nameof(Edit))]
    public Task<IActionResult> EditPost(int id, T input, CancellationToken token) => id <= 0
        ? Task.FromResult<IActionResult>(NotFound())
        : Save(input, id, token);

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken token)
    {
        var row = await Records.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, token);
        return row is null ? NotFound() : Page("Delete", row);
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeletePost(int id, CancellationToken token)
    {
        var row = await Set.FindAsync([id], token);
        if (row is null) return NotFound();
        Set.Remove(row);
        try
        {
            await Db.SaveChangesAsync(token);
            TempData["Notice"] = "Запис видалено.";
        }
        catch (DbUpdateConcurrencyException)
        {
            return NotFound();
        }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 547 })
        {
            TempData["Problem"] = "Запис ще використовується. Спочатку видаліть пов’язані записи або змініть їхній зв’язок.";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> Save(T input, int id, CancellationToken token)
    {
        var dest = id == 0 ? new T() : await Set.FindAsync([id], token);
        if (dest is null) return NotFound();
        if (ModelState.IsValid) await Validate(input, id, token);
        if (!ModelState.IsValid) return await Form(input, id, token);
        Copy(input, dest);
        if (id == 0) Set.Add(dest);
        try { await Db.SaveChangesAsync(token); }
        catch (DbUpdateConcurrencyException) { return NotFound(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 or 547 })
        {
            ModelState.AddModelError("", "Запис конфліктує з наявними даними. Перевірте унікальність номера та зв’язки.");
            return await Form(input, id, token);
        }
        TempData["Notice"] = id == 0 ? "Запис додано." : "Зміни збережено.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> Form(T model, int id, CancellationToken token)
    {
        await PrepareForm(token);
        ViewData["RecordId"] = id;
        return Page("Form", model);
    }

    private IActionResult Page(string name, object model)
    {
        ViewData["Section"] = Section;
        ViewData["NewTitle"] = NewTitle;
        return View($"~/Views/Records/{name}.cshtml", model);
    }

    protected static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed class ClientsController(CrmDb db) : RecordsController<Client>(db)
{
    protected override string Section => "Клієнти";
    protected override string NewTitle => "Додати клієнта";
    protected override void Copy(Client source, Client dest)
    {
        dest.Name = source.Name.Trim(); dest.Phone = Optional(source.Phone); dest.Email = Optional(source.Email);
    }
}

public sealed class ScootersController(CrmDb db) : RecordsController<Scooter>(db)
{
    protected override string Section => "Самокати";
    protected override string NewTitle => "Додати самокат";
    protected override IQueryable<Scooter> Records => Set.Include(x => x.Client);
    protected override async Task PrepareForm(CancellationToken token) => ViewData["Clients"] =
        new SelectList(await Db.Clients.AsNoTracking().OrderBy(x => x.Name).ToListAsync(token), "Id", "Name");
    protected override async Task Validate(Scooter input, int id, CancellationToken token)
    {
        input.Serial = input.Serial.Trim();
        if (!await Db.Clients.AnyAsync(x => x.Id == input.ClientId, token))
            ModelState.AddModelError(nameof(Scooter.ClientId), "Такого клієнта немає.");
        if (await Set.AnyAsync(x => x.Serial == input.Serial && x.Id != id, token))
            ModelState.AddModelError(nameof(Scooter.Serial), "Такий серійний номер уже є.");
    }
    protected override void Copy(Scooter source, Scooter dest)
    {
        dest.Model = source.Model.Trim(); dest.Serial = source.Serial.Trim(); dest.ClientId = source.ClientId; dest.Status = source.Status;
    }
}

public sealed class RequestsController(CrmDb db) : RecordsController<ServiceRequest>(db)
{
    protected override string Section => "Сервісні заявки";
    protected override string NewTitle => "Створити заявку";
    protected override IQueryable<ServiceRequest> Records => Set.Include(x => x.Scooter).ThenInclude(x => x!.Client);
    protected override async Task PrepareForm(CancellationToken token) => ViewData["Scooters"] =
        new SelectList(await Db.Scooters.AsNoTracking().OrderBy(x => x.Model)
            .Select(x => new { x.Id, Title = x.Model + " / " + x.Serial }).ToListAsync(token), "Id", "Title");
    protected override async Task Validate(ServiceRequest input, int id, CancellationToken token)
    {
        if (!await Db.Scooters.AnyAsync(x => x.Id == input.ScooterId, token))
            ModelState.AddModelError(nameof(ServiceRequest.ScooterId), "Такого самоката немає.");
        if (decimal.Round(input.Price, 2) != input.Price)
            ModelState.AddModelError(nameof(ServiceRequest.Price), "Ціна може мати не більше двох знаків після крапки.");
    }
    protected override void Copy(ServiceRequest source, ServiceRequest dest)
    {
        dest.Description = source.Description.Trim(); dest.ScooterId = source.ScooterId; dest.Status = source.Status; dest.Price = source.Price;
    }
}
