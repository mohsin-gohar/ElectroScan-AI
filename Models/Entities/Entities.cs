using ElectroScanAI.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace ElectroScanAI.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        [Required, StringLength(120)] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = string.Empty;
        [Required] public string PasswordHash { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.Client;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Electrician? ElectricianProfile { get; set; }
        public Company? CompanyProfile { get; set; }
    }

    public class Electrician
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        [StringLength(200)] public string? Bio { get; set; }
        [StringLength(60)] public string? LicenseNumber { get; set; }
        public int ExperienceYears { get; set; }
        public double Rating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }

    public class Company
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        [Required, StringLength(160)] public string CompanyName { get; set; } = string.Empty;
        [StringLength(500)] public string? Description { get; set; }
        [StringLength(120)] public string? Location { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }

    public class Job
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public Company? Company { get; set; }
        [Required, StringLength(160)] public string Title { get; set; } = string.Empty;
        [Required, StringLength(2000)] public string Description { get; set; } = string.Empty;
        [StringLength(120)] public string? Location { get; set; }
        public decimal Budget { get; set; }
        [StringLength(40)] public string Status { get; set; } = "Open";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }

    public class JobApplication
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public Job? Job { get; set; }
        public int ElectricianId { get; set; }
        public Electrician? Electrician { get; set; }
        [StringLength(2000)] public string? CoverLetter { get; set; }
        [StringLength(40)] public string Status { get; set; } = "Pending";
        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
    }

    public class AIScan
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        [StringLength(60)] public string ScanType { get; set; } = "General";
        [StringLength(260)] public string? ImagePath { get; set; }
        [StringLength(2000)] public string? Summary { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<ScanResult> Results { get; set; } = new List<ScanResult>();
    }

    public class ScanResult
    {
        public int Id { get; set; }
        public int AIScanId { get; set; }
        public AIScan? AIScan { get; set; }
        [Required, StringLength(200)] public string Issue { get; set; } = string.Empty;
        [StringLength(40)] public string Severity { get; set; } = "Medium";
        [StringLength(500)] public string? Recommendation { get; set; }
    }

    public class Subscription
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        [StringLength(60)] public string Plan { get; set; } = "Free";
        [StringLength(40)] public string Status { get; set; } = "Active";
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddMonths(1);
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Payment
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        [StringLength(200)] public string? Description { get; set; }
    }

    public class Message
    {
        public int Id { get; set; }
        public int SenderId { get; set; }
        public User? Sender { get; set; }
        public int ReceiverId { get; set; }
        public User? Receiver { get; set; }
        [Required, StringLength(2000)] public string Content { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; }
    }

    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        [Required, StringLength(120)] public string Title { get; set; } = string.Empty;
        [StringLength(500)] public string? Body { get; set; }
        [StringLength(40)] public string Type { get; set; } = "Info";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class Review
    {
        public int Id { get; set; }
        public int ReviewerId { get; set; }
        public User? Reviewer { get; set; }
        public int ElectricianId { get; set; }
        public Electrician? Electrician { get; set; }
        public int Rating { get; set; } = 5;
        [StringLength(1000)] public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class WireCalculation
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        public double Voltage { get; set; }
        public double Current { get; set; }
        public double Length { get; set; }
        [StringLength(40)] public string? WireSize { get; set; }
        [StringLength(400)] public string? Result { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class MarketRate
    {
        public int Id { get; set; }
        [Required, StringLength(120)] public string ServiceName { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        [StringLength(40)] public string Unit { get; set; } = "per hour";
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ContactMessage
    {
        public int Id { get; set; }
        [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = string.Empty;
        [StringLength(160)] public string? Subject { get; set; }
        [Required, StringLength(2000)] public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; }
    }

    public class ActivityLog
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User? User { get; set; }
        [Required, StringLength(120)] public string Action { get; set; } = string.Empty;
        [StringLength(500)] public string? Details { get; set; }
        [StringLength(60)] public string? IpAddress { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
