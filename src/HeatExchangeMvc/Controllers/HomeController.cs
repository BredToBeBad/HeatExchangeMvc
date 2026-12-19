using System.Security.Claims;
using System.Text.Json;
using ClosedXML.Excel;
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

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ExportExcel(CalculationInput input, string? temperatureChartImage, string? differenceChartImage)
    {
        if (!ModelState.IsValid)
            return BadRequest("Проверьте исходные данные перед экспортом.");

        CalculationResult result;
        try { result = calculator.Calculate(input); }
        catch (ArgumentException exception) { return BadRequest(exception.Message); }

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Результаты расчёта");
        sheet.Cell("A1").Value = "РАСЧЁТ ПРОТИВОТОЧНОГО ТЕПЛООБМЕНА";
        sheet.Range("A1:E1").Merge().Style.Font.Bold = true;
        sheet.Range("A1:E1").Style.Font.FontSize = 15;

        sheet.Cell("A3").Value = "Исходные данные";
        sheet.Cell("A3").Style.Font.Bold = true;
        var parameters = new (string Name, double Value, string Unit)[]
        {
            ("Высота слоя H", input.LayerHeight, "м"),
            ("Температура материала t′", input.MaterialInletTemperature, "°C"),
            ("Температура газа T′", input.GasInletTemperature, "°C"),
            ("Скорость газа wг", input.GasVelocity, "м/с"),
            ("Объёмная теплоёмкость газа cг", input.GasVolumetricHeatCapacity, "кДж/(м³·К)"),
            ("Расход материала Gм", input.MaterialMassFlow, "кг/с"),
            ("Теплоёмкость материала cм", input.MaterialSpecificHeat, "кДж/(кг·К)"),
            ("Коэффициент теплоотдачи αV", input.VolumetricHeatTransferCoefficient, "Вт/(м³·К)"),
            ("Диаметр аппарата D", input.ShaftDiameter, "м"),
            ("Число интервалов", input.NumberOfIntervals, "шт.")
        };
        sheet.Cell("A4").Value = "Параметр";
        sheet.Cell("B4").Value = "Значение";
        sheet.Cell("C4").Value = "Единица";
        for (var i = 0; i < parameters.Length; i++)
        {
            var row = i + 5;
            sheet.Cell(row, 1).Value = parameters[i].Name;
            sheet.Cell(row, 2).Value = parameters[i].Value;
            sheet.Cell(row, 3).Value = parameters[i].Unit;
        }

        var summaryRow = parameters.Length + 6;
        sheet.Cell(summaryRow, 1).Value = "Расчётные характеристики";
        sheet.Cell(summaryRow, 1).Style.Font.Bold = true;
        var summary = new (string Name, double Value, string Unit)[]
        {
            ("Площадь сечения S", result.CrossSectionArea, "м²"),
            ("Теплоёмкость газа Cг", result.GasHeatCapacityRate, "Вт/К"),
            ("Теплоёмкость материала Cм", result.MaterialHeatCapacityRate, "Вт/К"),
            ("Отношение m", result.CapacityRatio, "—"),
            ("Безразмерная высота слоя", result.DimensionlessLayerHeight, "—"),
            ("Коэффициент k", result.K, "—"),
            ("Начальная относительная разность", result.InitialRelativeDifference, "—")
        };
        sheet.Cell(summaryRow + 1, 1).Value = "Показатель";
        sheet.Cell(summaryRow + 1, 2).Value = "Значение";
        sheet.Cell(summaryRow + 1, 3).Value = "Единица";
        for (var i = 0; i < summary.Length; i++)
        {
            var row = summaryRow + 2 + i;
            sheet.Cell(row, 1).Value = summary[i].Name;
            sheet.Cell(row, 2).Value = summary[i].Value;
            sheet.Cell(row, 3).Value = summary[i].Unit;
        }

        var tableRow = summaryRow + summary.Length + 3;
        sheet.Cell(tableRow, 1).Value = "Температурное поле";
        sheet.Cell(tableRow, 1).Style.Font.Bold = true;
        sheet.Cell(tableRow + 1, 1).Value = "y, м";
        sheet.Cell(tableRow + 1, 2).Value = "x";
        sheet.Cell(tableRow + 1, 3).Value = "Материал t, °C";
        sheet.Cell(tableRow + 1, 4).Value = "Газ T, °C";
        sheet.Cell(tableRow + 1, 5).Value = "|T−t|, °C";
        for (var i = 0; i < result.Points.Count; i++)
        {
            var point = result.Points[i];
            var row = tableRow + 2 + i;
            sheet.Cell(row, 1).Value = point.HeightFromTop;
            sheet.Cell(row, 2).Value = point.RelativeHeight;
            sheet.Cell(row, 3).Value = point.MaterialTemperature;
            sheet.Cell(row, 4).Value = point.GasTemperature;
            sheet.Cell(row, 5).Value = point.TemperatureDifference;
        }

        FormatHeader(sheet.Range("A4:C4"));
        FormatHeader(sheet.Range(summaryRow + 1, 1, summaryRow + 1, 3));
        FormatHeader(sheet.Range(tableRow + 1, 1, tableRow + 1, 5));
        sheet.Columns(1, 5).AdjustToContents();
        sheet.SheetView.FreezeRows(tableRow + 1);

        AddChartImage(sheet, temperatureChartImage, "G2");
        AddChartImage(sheet, differenceChartImage, "G24");

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        var fileName = $"HeatExchange_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
        return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    private static void FormatHeader(IXLRange range)
    {
        range.Style.Font.Bold = true;
        range.Style.Fill.BackgroundColor = XLColor.LightGray;
    }

    private static void AddChartImage(IXLWorksheet sheet, string? dataUrl, string cell)
    {
        const string prefix = "data:image/png;base64,";
        if (string.IsNullOrWhiteSpace(dataUrl) || !dataUrl.StartsWith(prefix, StringComparison.Ordinal))
            return;

        try
        {
            var bytes = Convert.FromBase64String(dataUrl[prefix.Length..]);
            if (bytes.Length > 5_000_000) return;
            using var imageStream = new MemoryStream(bytes);
            sheet.AddPicture(imageStream).MoveTo(sheet.Cell(cell)).Scale(0.75);
        }
        catch (FormatException) { }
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