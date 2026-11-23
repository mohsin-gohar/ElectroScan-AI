using System.ComponentModel.DataAnnotations;
using ElectroScanAI.Models.Enums;

namespace ElectroScanAI.Models.Entities;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(160), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Client;

    [MaxLength(32)]
    public string? Phone { get; set; }

    [MaxLength(300)]
    public string? AvatarUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    public Electrician? ElectricianProfile { get; set; }
    public Company? CompanyProfile { get; set; }

    public string Initials
    {
        get
        {
            var parts = FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "?";
            return string.Concat(parts.Take(2).Select(p => char.ToUpperInvariant(p[0])));
        }
    }

    public string FirstName => FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? FullName;
}

public class Electrician
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [MaxLength(120)]
    public string Specialty { get; set; } = "Industrial & Commercial";

    [Range(0, 60)]
    public int ExperienceYears { get; set; }

    public decimal HourlyRate { get; set; }

    public double Rating { get; set; } = 5.0;

    public int TotalReviews { get; set; }

    public int TotalJobsCompleted { get; set; }

    [MaxLength(1200)]
    public string? Bio { get; set; }

    [MaxLength(80)]
    public string? City { get; set; }

    [MaxLength(60)]
    public string? CertificationNumber { get; set; }

    public bool IsVerified { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}

public class Company
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    [Required, MaxLength(140)]
    public string CompanyName { get; set; } = string.Empty;

    [MaxLength(60)]
    public string? RegistrationNumber { get; set; }

    [MaxLength(80)]
    public string? Industry { get; set; }

    [MaxLength(160)]
    public string? Website { get; set; }

    [MaxLength(240)]
    public string? Address { get; set; }

    [MaxLength(80)]
    public string? City { get; set; }

    [MaxLength(300)]
    public string? LogoUrl { get; set; }

    public bool IsVerified { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Job> Jobs { get; set; } = new List<Job>();
}
