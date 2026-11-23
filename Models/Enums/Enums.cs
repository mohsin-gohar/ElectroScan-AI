namespace ElectroScanAI.Models.Enums;

public enum UserRole
{
    Admin = 0,
    Electrician = 1,
    Company = 2,
    Client = 3
}

public enum PaymentStatus
{
    Pending = 0,
    Paid = 1,
    Failed = 2,
    Refunded = 3
}

public enum JobStatus
{
    Open = 0,
    InProgress = 1,
    Closed = 2,
    Cancelled = 3
}

public enum ApplicationStatus
{
    Pending = 0,
    Shortlisted = 1,
    Accepted = 2,
    Rejected = 3
}

public enum RiskLevel
{
    Low = 0,
    Moderate = 1,
    High = 2,
    Critical = 3
}

public enum SubscriptionStatus
{
    Trial = 0,
    Active = 1,
    Expired = 2,
    Cancelled = 3
}

public enum ScanStatus
{
    Queued = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3
}
