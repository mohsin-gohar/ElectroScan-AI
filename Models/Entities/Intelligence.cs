using System.ComponentModel.DataAnnotations;
using ElectroScanAI.Models.Enums;

namespace ElectroScanAI.Models.Entities;

public class AIScan
{
    public int Id { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    [Required, MaxLength(160)]
    public string Title { get; set; } = "Panel inspection";

    [MaxLength(80)]
    public string ScanType { get; set; } = "Panel Health";

    [MaxLength(300)]
    public string? ImageUrl { get; set; }

    public int HealthScore { get; set; }

    public RiskLevel RiskLevel { get; set; } = RiskLevel.Low;

    public ScanStatus Status { get; set; } = ScanStatus.Completed;

    [MaxLength(1200)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ScanResult> Results { get; set; } = new List<ScanResult>();
}

public class ScanResult
{
    public int Id { get; set; }

    public int AIScanId { get; set; }
    public AIScan AIScan { get; set; } = null!;

    [MaxLength(80)]
    public string Category { get; set; } = "General";

    [MaxLength(400)]
    public string Finding { get; set; } = string.Empty;

    [MaxLength(40)]
    public string Severity { get; set; } = "Info";

    [MaxLength(600)]
    public string? Recommendation { get; set; }
}

public class WireCalculation
{
    public int Id { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    public double LoadWatts { get; set; }

    public double Voltage { get; set; } = 230;

    public double DistanceMeters { get; set; }

    [MaxLength(20)]
    public string Phase { get; set; } = "Single";

    public double WireSizeMm2 { get; set; }

    public double VoltageDropPercent { get; set; }

    public double RecommendedBreaker { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class MarketRate
{
    public int Id { get; set; }

    [MaxLength(120)]
    public string Item { get; set; } = string.Empty;

    [MaxLength(40)]
    public string Unit { get; set; } = "per point";

    public decimal Rate { get; set; }

    [MaxLength(80)]
    public string Region { get; set; } = "National";

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
