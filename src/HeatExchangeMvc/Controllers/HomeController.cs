using System.Text.Json;
using HeatExchangeMvc.Data;
using HeatExchangeMvc.Models;
using HeatExchangeMvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace HeatExchangeMvc.Controllers;
public class HomeController(HeatExchangeCalculator calculator,CalculationDbContext db):Controller {
 [HttpGet] public IActionResult Index(){var p=new CalculationInput();ViewBag.Result=calculator.Calculate(p);return View(p);}
 [HttpPost][ValidateAntiForgeryToken] public IActionResult Calculate(CalculationInput p){if(!ModelState.IsValid){ViewBag.Result=calculator.Calculate(new());return View("Index",p);}try{ViewBag.Result=calculator.Calculate(p);}catch(ArgumentException e){ModelState.AddModelError("",e.Message);ViewBag.Result=calculator.Calculate(new());}return View("Index",p);}
 [HttpPost][ValidateAntiForgeryToken] public async Task<IActionResult> Save(CalculationInput p){if(!ModelState.IsValid)return RedirectToAction(nameof(Index));var r=calculator.Calculate(p);db.SavedCalculations.Add(new SavedCalculation{Name=string.IsNullOrWhiteSpace(p.Name)?$"Расчёт {DateTime.Now:g}":p.Name!,InputJson=JsonSerializer.Serialize(p),ResultJson=JsonSerializer.Serialize(r)});await db.SaveChangesAsync();TempData["Message"]="Вариант расчёта сохранён.";return RedirectToAction(nameof(Saved));}
 [HttpGet] public async Task<IActionResult> Saved(){return View(await db.SavedCalculations.OrderByDescending(x=>x.CreatedAt).ToListAsync());}
 [HttpGet] public async Task<IActionResult> Open(int id){var item=await db.SavedCalculations.FindAsync(id);if(item is null)return NotFound();var p=JsonSerializer.Deserialize<CalculationInput>(item.InputJson)??new();ViewBag.Result=JsonSerializer.Deserialize<CalculationResult>(item.ResultJson);return View("Index",p);}
 [HttpPost][ValidateAntiForgeryToken] public async Task<IActionResult> Delete(int id){var item=await db.SavedCalculations.FindAsync(id);if(item!=null){db.Remove(item);await db.SaveChangesAsync();}return RedirectToAction(nameof(Saved));}
}
