using System.Security.Claims;
using Electroscann_ai.Data;
using Electroscann_ai.Models.ViewModels;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electroscann_ai.Controllers;

public class CalculatorController : Controller
{
    private static readonly (double Size, double Amps)[] CableTable =
    {
        (1.5, 14), (2.5, 19), (4, 25), (6, 32), (10, 44), (16, 59), (25, 77),
        (35, 96), (50, 117), (70, 149), (95, 180), (120, 208), (150, 236), (185, 268), (240, 300)
    };

    private static readonly double[] Breakers = { 6, 10, 16, 20, 25, 32, 40, 50, 63, 80, 100, 125, 160, 200, 250, 315 };

    private const double CopperResistivity = 0.0175; // Ω·mm²/m at 20°C

    private readonly ElectroscannDbContext _db;

    public CalculatorController(ElectroscannDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new WireCalculatorViewModel();
        await LoadRecentAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(WireCalculatorViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadRecentAsync(model);
            return View(nameof(Index), model);
        }

        var threePhase = string.Equals(model.Phase, "Three", StringComparison.OrdinalIgnoreCase);
        var voltage = model.Voltage;

        if (threePhase && voltage < 300)
        {
            voltage = 400;
        }

        var current = threePhase
            ? model.LoadWatts / (Math.Sqrt(3) * voltage)
            : model.LoadWatts / voltage;

        var selectedSize = CableTable[^1].Size;
        var selectedDrop = double.MaxValue;
        var selectedDropPercent = double.MaxValue;

        foreach (var cable in CableTable)
        {
            if (cable.Amps < current * 1.15)
            {
                continue;
            }

            var dropVolts = threePhase
                ? Math.Sqrt(3) * model.DistanceMeters * current * CopperResistivity / cable.Size
                : 2 * model.DistanceMeters * current * CopperResistivity / cable.Size;

            var dropPercent = dropVolts / voltage * 100;

            selectedSize = cable.Size;
            selectedDrop = dropVolts;
            selectedDropPercent = dropPercent;

            if (dropPercent <= 3)
            {
                break;
            }
        }

        model.HasResult = true;
        model.Current = Math.Round(current, 1);
        model.WireSizeMm2 = selectedSize;
        model.VoltageDropVolts = Math.Round(selectedDrop, 2);
        model.VoltageDropPercent = Math.Round(selectedDropPercent, 2);
        model.RecommendedBreaker = Breakers.FirstOrDefault(b => b >= current * 1.25, Breakers[^1]);
        model.RecommendedCable = $"{selectedSize:0.#} mm² copper · {(threePhase ? "4-core" : "2-core")}";

        if (User.Identity?.IsAuthenticated == true)
        {
            _db.WireCalculations.Add(new WireCalculation
            {
                UserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!),
                LoadWatts = model.LoadWatts,
                Voltage = voltage,
                DistanceMeters = model.DistanceMeters,
                Phase = threePhase ? "Three" : "Single",
                WireSizeMm2 = model.WireSizeMm2,
                VoltageDropPercent = model.VoltageDropPercent,
                RecommendedBreaker = model.RecommendedBreaker,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
        }

        await LoadRecentAsync(model);
        return View(nameof(Index), model);
    }

    private async Task LoadRecentAsync(WireCalculatorViewModel model)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return;
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        model.Recent = await _db.WireCalculations
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .Take(5)
            .ToListAsync();
    }
}
