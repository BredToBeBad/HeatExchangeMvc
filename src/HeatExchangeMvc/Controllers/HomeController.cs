using System.Security.Claims;
using System.Text.Json;
using HeatExchangeMvc.Data;
using HeatExchangeMvc.Models;
using HeatExchangeMvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HeatExchangeMvc.Controllers;

public class HomeController(HeatExchangeCalculator calculator, CalculationDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var input = new CalculationInput();
        ViewBag.Result = calculator.Calculate(input);
        return View(input);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Calculate(CalculationInput input)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Result = calculator.Calculate(new());
            return View("Index", input);
        }

        try { ViewBag.Result = calculator.Calculate(input); }
        catch (ArgumentException exception)
        {
            ModelState.AddModelError("", exception.Message);
            ViewBag.Result = calculator.Calculate(new());
        }

        return View("Index", input);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CalculationInput input)
    {
        if (!ModelState.IsValid) return RedirectToAction(nameof(Index));

        var result = calculator.Calculate(input);
        db.SavedCalculations.Add(new SavedCalculation
        {
            Name = string.IsNullOrWhiteSpace(input.Name) ? $"Расчёт {DateTime.Now:g}" : input.Name!,
            InputJson = JsonSerializer.Serialize(input),
            ResultJson = JsonSerializer.Serialize(result),
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!
        });

        await db.SaveChangesAsync();
        TempData["Message"] = "Вариант расчёта сохранён.";
        return RedirectToAction(nameof(Saved));
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Saved()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var items = await db.SavedCalculations
            .Where(item => item.UserId == userId)
            .OrderByDescending(item => item.CreatedAt)
            .ToListAsync();

        return View(items);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Open(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var item = await db.SavedCalculations
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (item is null) return NotFound();

        var input = JsonSerializer.Deserialize<CalculationInput>(item.InputJson) ?? new();
        ViewBag.Result = JsonSerializer.Deserialize<CalculationResult>(item.ResultJson);
        return View("Index", input);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var item = await db.SavedCalculations
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

        if (item is not null)
        {
            db.SavedCalculations.Remove(item);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Saved));
    }
}
