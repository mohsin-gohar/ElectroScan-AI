using System.ComponentModel.DataAnnotations;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;

namespace Electroscann_ai.Models.ViewModels;

public class RegisterViewModel
{
    [Required(ErrorMessage = "Please enter your full name.")]
    [StringLength(120, MinimumLength = 3)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    [Display(Name = "Phone number")]
    public string? Phone { get; set; }

    [Required(ErrorMessage = "Choose an account type.")]
    [Display(Name = "I am a")]
    public UserRole Role { get; set; } = UserRole.Client;

    [StringLength(140)]
    [Display(Name = "Company name")]
    public string? CompanyName { get; set; }

    [StringLength(120)]
    [Display(Name = "Specialty")]
    public string? Specialty { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please confirm your password.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ContactViewModel
{
    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(160)]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(32)]
    public string? Phone { get; set; }

    [Required, StringLength(160)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(3000, MinimumLength = 10)]
    [Display(Name = "Message")]
    public string Message { get; set; } = string.Empty;
}

public class ScanRequestViewModel
{
    [Required, StringLength(160)]
    [Display(Name = "Report title")]
    public string Title { get; set; } = "Panel inspection";

    [Required]
    [Display(Name = "Inspection type")]
    public string ScanType { get; set; } = "Panel Health";

    [Range(110, 480, ErrorMessage = "Enter a voltage between 110V and 480V.")]
    [Display(Name = "Measured voltage (V)")]
    public double Voltage { get; set; } = 230;

    [Range(0, 400, ErrorMessage = "Enter a current between 0A and 400A.")]
    [Display(Name = "Measured current (A)")]
    public double Current { get; set; } = 32;

    [Range(0.1, 1000, ErrorMessage = "Insulation resistance must be above 0.1 MΩ.")]
    [Display(Name = "Insulation resistance (MΩ)")]
    public double InsulationResistance { get; set; } = 50;

    [Range(0, 500)]
    [Display(Name = "Connected load (kW)")]
    public double LoadKw { get; set; } = 6;

    [Range(0, 60)]
    [Display(Name = "Panel age (years)")]
    public int PanelAge { get; set; } = 8;

    [StringLength(600)]
    [Display(Name = "Observations")]
    public string? Notes { get; set; }
}

public class ScanOutcomeViewModel
{
    public AIScan Scan { get; set; } = null!;
    public IReadOnlyList<ScanResult> Results { get; set; } = Array.Empty<ScanResult>();
    public int Score { get; set; }
    public RiskLevel Risk { get; set; }
    public string RiskLabel => Risk.ToString();
}

public class WireCalculatorViewModel
{
    [Range(50, 500000, ErrorMessage = "Load must be between 50W and 500kW.")]
    [Display(Name = "Connected load (W)")]
    public double LoadWatts { get; set; } = 3500;

    [Range(110, 480)]
    [Display(Name = "System voltage (V)")]
    public double Voltage { get; set; } = 230;

    [Range(1, 500)]
    [Display(Name = "Cable run (m)")]
    public double DistanceMeters { get; set; } = 20;

    [Display(Name = "Phase")]
    public string Phase { get; set; } = "Single";

    public bool HasResult { get; set; }
    public double Current { get; set; }
    public double WireSizeMm2 { get; set; }
    public double VoltageDropPercent { get; set; }
    public double VoltageDropVolts { get; set; }
    public double RecommendedBreaker { get; set; }
    public string RecommendedCable { get; set; } = string.Empty;
    public IReadOnlyList<WireCalculation> Recent { get; set; } = Array.Empty<WireCalculation>();
}

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int TotalElectricians { get; set; }
    public int TotalCompanies { get; set; }
    public int TotalJobs { get; set; }
    public int OpenJobs { get; set; }
    public int PendingApplications { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal RevenueThisMonth { get; set; }
    public decimal RevenueLastMonth { get; set; }
    public int ActiveSubscriptions { get; set; }
    public int ScansThisMonth { get; set; }
    public double AverageHealthScore { get; set; }
    public int NewUsersThisMonth { get; set; }
    public int UnreadMessages { get; set; }
    public List<MonthlyPoint> MonthlyRevenue { get; set; } = new();
    public decimal RevenuePeak { get; set; }
    public List<User> RecentUsers { get; set; } = new();
    public List<ActivityLog> RecentActivity { get; set; } = new();
    public List<AIScan> RecentScans { get; set; } = new();
    public List<(string Label, int Count)> RoleDistribution { get; set; } = new();

    public decimal RevenueGrowthPercent =>
        RevenueLastMonth <= 0 ? 0 : Math.Round((RevenueThisMonth - RevenueLastMonth) / RevenueLastMonth * 100, 1);
}

public class MonthlyPoint
{
    public string Label { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Count { get; set; }
    public double HeightPercent { get; set; }
}

public class PortalDashboardViewModel
{
    public User User { get; set; } = null!;
    public Electrician? Electrician { get; set; }
    public Company? Company { get; set; }
    public Subscription? Subscription { get; set; }
    public int UnreadMessages { get; set; }
    public int UnreadNotifications { get; set; }
    public decimal SpendThisYear { get; set; }
    public double AverageHealthScore { get; set; }

    public List<JobApplication> Applications { get; set; } = new();
    public List<Job> RecommendedJobs { get; set; } = new();
    public List<Job> CompanyJobs { get; set; } = new();
    public List<JobApplication> ReceivedApplications { get; set; } = new();
    public List<AIScan> Scans { get; set; } = new();
    public List<Message> RecentMessages { get; set; } = new();
    public List<Notification> Notifications { get; set; } = new();
    public List<Electrician> TopTalent { get; set; } = new();
}

public class JobIndexViewModel
{
    public List<Job> Jobs { get; set; } = new();
    public List<string> Categories { get; set; } = new();
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string? Type { get; set; }
    public int TotalOpen { get; set; }
    public decimal AverageBudget { get; set; }
    public int CompanyCount { get; set; }
}

public class MessageCenterViewModel
{
    public List<Message> Inbox { get; set; } = new();
    public List<Message> Sent { get; set; } = new();
    public List<User> Recipients { get; set; } = new();
    public string Tab { get; set; } = "inbox";
}

public class SettingsViewModel
{
    public int TotalUsers { get; set; }
    public string Environment { get; set; } = "Development";
    public string DatabaseProvider { get; set; } = "SQLite";
    public string Version { get; set; } = "3.4.0";
}
