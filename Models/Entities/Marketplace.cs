using System.ComponentModel.DataAnnotations;
using ElectroScanAI.Models.Enums;

namespace ElectroScanAI.Models.Entities;

public class Job
{
    public int Id { get; set; }

    public int CompanyId { get; set; }
    public Company Company { get; set; } = null!;

    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(80)]
    public string Category { get; set; } = "Installation";

    [MaxLength(120)]
    public string Location { get; set; } = "Remote";

    public decimal Budget { get; set; }

    [MaxLength(40)]
    public string JobType { get; set; } = "Full-time";

    [MaxLength(40)]
    public string Urgency { get; set; } = "Standard";

    public JobStatus Status { get; set; } = JobStatus.Open;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? Deadline { get; set; }

    public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();

    public string StatusLabel => Status switch
    {
        JobStatus.Open => "Open",
        JobStatus.InProgress => "In progress",
        JobStatus.Closed => "Closed",
        _ => "Cancelled"
    };
}

public class JobApplication
{
    public int Id { get; set; }

    public int JobId { get; set; }
    public Job Job { get; set; } = null!;

    public int ElectricianId { get; set; }
    public Electrician Electrician { get; set; } = null!;

    [MaxLength(2000)]
    public string? CoverLetter { get; set; }

    public decimal ProposedRate { get; set; }

    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Review
{
    public int Id { get; set; }

    public int ReviewerId { get; set; }
    public User Reviewer { get; set; } = null!;

    public int ElectricianId { get; set; }
    public Electrician Electrician { get; set; } = null!;

    [Range(1, 5)]
    public int Rating { get; set; } = 5;

    [MaxLength(1200)]
    public string? Comment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
