using ElectroScanAI.Data;
using ElectroScanAI.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    [Authorize]
    public class CalculatorController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public CalculatorController(ElectroscannDbContext context) { _context = context; }

        public IActionResult Index() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Calculate(double voltage, double current, double length, string? loadType)
        {
            if (voltage <= 0 || current <= 0 || length <= 0)
            {
                TempData["Error"] = "Please enter valid positive values.";
                return RedirectToAction("Index");
            }

            // Copper, 3% voltage drop max
            const double K = 12.9;
            var vdMax = voltage * 0.03;
            var requiredCM = (2 * K * current * length) / vdMax;

            // AWG -> circular mils (approx)
            var table = new (string awg, double cm)[]
            {
                ("14", 4110), ("12", 6530), ("10", 10380), ("8", 16510), ("6", 26240),
                ("4", 41740), ("3", 52620), ("2", 66360), ("1", 83690), ("1/0", 105600),
                ("2/0", 133100), ("3/0", 167800), ("4/0", 211600)
            };

            string recommended = "4/0";
            foreach (var (awg, cm) in table)
            {
                if (cm >= requiredCM) { recommended = awg; break; }
            }
            // if required exceeds table, recommend upsizing
            if (requiredCM > table.Last().cm) recommended = "Larger than 4/0 (parallel runs)";

            var breaker = current <= 15 ? 15 : current <= 20 ? 20 : current <= 30 ? 30 : current <= 40 ? 40 : current <= 50 ? 50 : 60;
            var result = $"Recommended conductor: {recommended} AWG copper. Breaker size: {breaker}A. Voltage drop limit 3%.";

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(userIdClaim, out var uid))
            {
                _context.WireCalculations.Add(new WireCalculation { UserId = uid, Voltage = voltage, Current = current, Length = length, WireSize = recommended, Result = result });
                await _context.SaveChangesAsync();
            }

            TempData["Result"] = result;
            TempData["Inputs"] = $"V={voltage}, I={current}A, L={length}ft, Load={loadType}";
            return RedirectToAction("Index");
        }
    }
}
