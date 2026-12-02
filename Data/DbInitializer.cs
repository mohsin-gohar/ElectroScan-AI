using ElectroScanAI.Data;
using ElectroScanAI.Models;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using ElectroScanAI.Services;
using Microsoft.EntityFrameworkCore;

namespace ElectroScanAI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ElectroscannDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Users.Any()) return;

            var admin = new User { FullName = "System Admin", Email = "admin@electroscann.ai", PasswordHash = PasswordHasher.Hash("Admin123!"), Role = UserRole.Admin };
            var electricianUser = new User { FullName = "John Electrician", Email = "electrician@electroscann.ai", PasswordHash = PasswordHasher.Hash("Electrician123!"), Role = UserRole.Electrician };
            var companyUser = new User { FullName = "Acme Company", Email = "company@electroscann.ai", PasswordHash = PasswordHasher.Hash("Company123!"), Role = UserRole.Company };
            var clientUser = new User { FullName = "Jane Client", Email = "client@electroscann.ai", PasswordHash = PasswordHasher.Hash("Client123!"), Role = UserRole.Client };

            context.Users.AddRange(admin, electricianUser, companyUser, clientUser);
            context.SaveChanges();

            var electrician = new Electrician { UserId = electricianUser.Id, Bio = "Licensed residential & commercial electrician", LicenseNumber = "EL-1001", ExperienceYears = 8, Rating = 4.7 };
            var company = new Company { UserId = companyUser.Id, CompanyName = "Acme Electrical Services", Description = "Full-service electrical contractor", Location = "New York, NY" };
            context.Electricians.Add(electrician);
            context.Companies.Add(company);
            context.SaveChanges();

            var job1 = new Job { CompanyId = company.Id, Title = "Rewire 3-bedroom house", Description = "Complete rewire of a 3-bedroom home including panel upgrade.", Location = "Brooklyn, NY", Budget = 4500, Status = "Open" };
            var job2 = new Job { CompanyId = company.Id, Title = "Install EV charger", Description = "Level 2 EV charger installation in garage.", Location = "Queens, NY", Budget = 1200, Status = "Open" };
            context.Jobs.AddRange(job1, job2);
            context.SaveChanges();

            context.JobApplications.Add(new JobApplication { JobId = job1.Id, ElectricianId = electrician.Id, CoverLetter = "I have 8 years experience with residential rewiring.", Status = "Pending" });

            context.MarketRates.AddRange(
                new MarketRate { ServiceName = "Residential wiring", Rate = 85, Unit = "per hour" },
                new MarketRate { ServiceName = "Panel upgrade", Rate = 1500, Unit = "per job" },
                new MarketRate { ServiceName = "EV charger install", Rate = 1200, Unit = "per job" }
            );

            context.Subscriptions.Add(new Subscription { UserId = companyUser.Id, Plan = "Pro", Status = "Active", Price = 49.99m });
            context.Payments.AddRange(
                new Payment { UserId = companyUser.Id, Amount = 49.99m, Status = PaymentStatus.Paid, Description = "Pro subscription" },
                new Payment { UserId = clientUser.Id, Amount = 250m, Status = PaymentStatus.Paid, Description = "Service booking" }
            );

            var scan = new AIScan { UserId = clientUser.Id, ScanType = "Panel", Summary = "Minor overheating detected on breaker #4." };
            context.AIScans.Add(scan);
            context.SaveChanges();
            context.ScanResults.Add(new ScanResult { AIScanId = scan.Id, Issue = "Overheating breaker", Severity = "Medium", Recommendation = "Replace breaker and inspect load balance." });

            context.Messages.AddRange(
                new Message { SenderId = clientUser.Id, ReceiverId = electricianUser.Id, Content = "Hi, can you inspect my panel this week?" },
                new Message { SenderId = electricianUser.Id, ReceiverId = clientUser.Id, Content = "Yes, I have availability Thursday." }
            );

            context.Notifications.AddRange(
                new Notification { UserId = admin.Id, Title = "New user registered", Body = "A new client joined the platform.", Type = "Info" },
                new Notification { UserId = electricianUser.Id, Title = "New job posted", Body = "Rewire 3-bedroom house", Type = "Job" }
            );

            context.Reviews.Add(new Review { ReviewerId = clientUser.Id, ElectricianId = electrician.Id, Rating = 5, Comment = "Excellent work, very professional." });

            context.WireCalculations.Add(new WireCalculation { UserId = clientUser.Id, Voltage = 120, Current = 20, Length = 50, WireSize = "12 AWG", Result = "12 AWG copper recommended" });

            context.ContactMessages.Add(new ContactMessage { Name = "Visitor", Email = "visitor@example.com", Subject = "Inquiry", Message = "Do you service my area?" });

            context.ActivityLogs.Add(new ActivityLog { UserId = admin.Id, Action = "Seed", Details = "Initial seed data created", IpAddress = "127.0.0.1" });

            context.SaveChanges();
        }
    }
}
