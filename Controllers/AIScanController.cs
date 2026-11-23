using System.Security.Claims;
using Electroscann_ai.Data;
using Electroscann_ai.Models.ViewModels;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Electroscann_ai.Controllers;

public class AIScanController : Controller
{
    private readonly ElectroscannDbContext _db;

    public AIScanController(ElectroscannDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = GetUserId();
            ViewBag.RecentScans = await _db.AIScans
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.CreatedAt)
                .Take(4)
                .ToListAsync();
        }

        return View(new ScanRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Run(ScanRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var uid = GetUserId();
                ViewBag.RecentScans = await _db.AIScans
                    .Where(s => s.UserId == uid)
                    .OrderByDescending(s => s.CreatedAt)
                    .Take(4)
                    .ToListAsync();
            }

            return View(nameof(Index), model);
        }

        var (score, risk, findings) = Analyze(model);

        var scan = new AIScan
        {
            UserId = User.Identity?.IsAuthenticated == true ? GetUserId() : null,
            Title = model.Title.Trim(),
            ScanType = model.ScanType,
            HealthScore = score,
            RiskLevel = risk,
            Status = ScanStatus.Completed,
            Notes = string.IsNullOrWhiteSpace(model.Notes)
                ? $"Voltage {model.Voltage:0}V · Current {model.Current:0}A · Insulation {model.InsulationResistance:0.#}MΩ · Load {model.LoadKw:0.#}kW"
                : model.Notes.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        scan.Results = findings;
        _db.AIScans.Add(scan);

        if (scan.UserId.HasValue)
        {
            _db.Notifications.Add(new Notification
            {
                UserId = scan.UserId.Value,
                Title = "Scan report ready",
                Body = $"{scan.Title} scored {score}/100 ({risk} risk).",
                Type = score >= 68 ? "success" : "warning",
                CreatedAt = DateTime.UtcNow
            });

            _db.ActivityLogs.Add(new ActivityLog
            {
                UserId = scan.UserId.Value,
                Action = "Generated AI scan",
                Details = scan.Title,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
            });
        }

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Result), new { id = scan.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Result(int id)
    {
        var scan = await _db.AIScans
            .Include(s => s.Results)
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (scan is null)
        {
            return NotFound();
        }

        var model = new ScanOutcomeViewModel
        {
            Scan = scan,
            Score = scan.HealthScore,
            Risk = scan.RiskLevel,
            Results = scan.Results
                .OrderByDescending(r => SeverityRank(r.Severity))
                .ThenBy(r => r.Category)
                .ToList()
        };

        return View(model);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> MyScans()
    {
        var userId = GetUserId();
        var scans = await _db.AIScans
            .Include(s => s.Results)
            .Where(s => s.UserId == userId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        return View(scans);
    }

    private static (int Score, RiskLevel Risk, List<ScanResult> Findings) Analyze(ScanRequestViewModel model)
    {
        var score = 100;
        var findings = new List<ScanResult>();

        void Add(string category, string finding, string severity, string recommendation)
        {
            findings.Add(new ScanResult
            {
                Category = category,
                Finding = finding,
                Severity = severity,
                Recommendation = recommendation
            });
        }

        var nominal = model.Voltage > 300 ? 400d : 230d;
        var deviation = Math.Abs(model.Voltage - nominal) / nominal * 100;

        if (deviation > 8)
        {
            score -= 12;
            Add("Voltage", $"Supply voltage deviates {deviation:0.0}% from nominal {nominal:0}V.", "High",
                "Investigate the supply, neutral integrity and transformer tap settings.");
        }
        else if (deviation > 4)
        {
            score -= 5;
            Add("Voltage", $"Voltage is {deviation:0.0}% outside nominal — within tolerance but worth monitoring.", "Moderate",
                "Log voltage over 24 hours and re-check during peak load.");
        }

        if (model.InsulationResistance < 1)
        {
            score -= 28;
            Add("Insulation", $"Insulation resistance is {model.InsulationResistance:0.##}MΩ — below the 1MΩ minimum.", "Critical",
                "Isolate the circuit immediately and inspect for damaged cable or moisture ingress.");
        }
        else if (model.InsulationResistance < 5)
        {
            score -= 15;
            Add("Insulation", $"Insulation resistance of {model.InsulationResistance:0.##}MΩ is degraded.", "High",
                "Schedule an insulation resistance test on each outgoing circuit and replace failing runs.");
        }
        else if (model.InsulationResistance < 20)
        {
            score -= 6;
            Add("Insulation", $"Insulation resistance of {model.InsulationResistance:0.##}MΩ is acceptable but trending low.", "Moderate",
                "Re-test at the next service interval and keep a trend record.");
        }

        if (model.Current > 200)
        {
            score -= 12;
            Add("Load", $"Measured current of {model.Current:0}A is close to typical board capacity.", "High",
                "Perform a full load study and rebalance circuits before adding new load.");
        }
        else if (model.Current > 100)
        {
            score -= 5;
            Add("Load", $"Measured current of {model.Current:0}A leaves limited headroom.", "Moderate",
                "Confirm spare capacity on the main switch and distribution board.");
        }

        if (model.LoadKw > 12)
        {
            score -= 14;
            Add("Capacity", $"Connected load of {model.LoadKw:0.#}kW exceeds a comfortable single-board limit.", "High",
                "Split the load across additional ways or upgrade the distribution board.");
        }
        else if (model.LoadKw > 8)
        {
            score -= 6;
            Add("Capacity", $"Connected load of {model.LoadKw:0.#}kW is near the board's design ceiling.", "Moderate",
                "Plan a load schedule and reserve capacity for future circuits.");
        }

        if (model.PanelAge >= 20)
        {
            score -= 16;
            Add("Condition", $"Panel is {model.PanelAge} years old and beyond typical service life.", "High",
                "Plan a distribution board replacement and verify protective device ratings.");
        }
        else if (model.PanelAge >= 12)
        {
            score -= 8;
            Add("Condition", $"Panel is {model.PanelAge} years old — inspect busbars and terminations.", "Moderate",
                "Thermal-scan all terminations and re-torque to specification.");
        }
        else if (model.PanelAge >= 8)
        {
            score -= 3;
            Add("Condition", $"Panel age of {model.PanelAge} years is typical for a service inspection.", "Info",
                "Continue the 12-month inspection cycle.");
        }

        var notes = (model.Notes ?? string.Empty).ToLowerInvariant();
        var keywords = new[] { "spark", "burn", "scorch", "smell", "buzz", "trip", "hot" };
        var hits = keywords.Count(notes.Contains);
        if (hits > 0)
        {
            var penalty = Math.Min(hits * 8, 20);
            score -= penalty;
            Add("Observations", $"Reported symptoms match {hits} thermal or arcing indicator(s).", hits >= 2 ? "Critical" : "High",
                "Isolate the affected circuit, inspect for arcing damage and replace any degraded components.");
        }

        score = Math.Clamp(score, 15, 99);

        var risk = score >= 85 ? RiskLevel.Low
            : score >= 68 ? RiskLevel.Moderate
            : score >= 50 ? RiskLevel.High
            : RiskLevel.Critical;

        if (findings.Count == 0)
        {
            Add("Summary", "No anomalies detected across voltage, insulation and load readings.", "Info",
                "No action required. Keep the report for your compliance record.");
        }
        else if (score >= 85)
        {
            Add("Summary", "All measured parameters are within tolerance.", "Info",
                "Maintain the current inspection schedule.");
        }

        return (score, risk, findings);
    }

    private static int SeverityRank(string severity) => severity switch
    {
        "Critical" => 4,
        "High" => 3,
        "Moderate" => 2,
        _ => 1
    };

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
