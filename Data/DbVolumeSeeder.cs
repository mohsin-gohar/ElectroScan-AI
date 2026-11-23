using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Electroscann_ai.Services;

namespace Electroscann_ai.Data;

/// <summary>
/// Adds production-scale volume on top of the curated demo seed so dashboards,
/// charts and marketplace pages look like a live system.
/// </summary>
public static class DbVolumeSeeder
{
    public static void Seed(ElectroscannDbContext db)
    {
        var rnd = new Random(9917);
        var now = DateTime.UtcNow;

        var firstNames = new[]
        {
            "Adeel", "Bushra", "Cyrus", "Dania", "Emaan", "Faizan", "Ghazal", "Haris", "Iqra", "Junaid",
            "Kiran", "Laiba", "Maaz", "Nimra", "Owais", "Palwasha", "Qasim", "Rida", "Saad", "Tooba",
            "Umair", "Wajiha", "Yasir", "Zara", "Areeba", "Bilal", "Dua", "Fahad", "Hania", "Jibran"
        };
        var lastNames = new[]
        {
            "Ali", "Baig", "Chaudhry", "Dar", "Ellahi", "Fayyaz", "Gill", "Hussain", "Ilyas", "Jamil",
            "Khan", "Latif", "Malik", "Nadeem", "Omer", "Pervez", "Qureshi", "Rashid", "Saeed", "Tariq"
        };
        var cities = new[] { "Lahore", "Karachi", "Islamabad", "Faisalabad", "Multan", "Peshawar", "Rawalpindi", "Sialkot" };
        var specialties = new[]
        {
            "Industrial & Commercial", "Smart Home Automation", "Solar & Battery Storage", "Panel Diagnostics",
            "EV Charging Infrastructure", "Fire & Safety Systems", "Residential Wiring", "Data Centre Power"
        };

        string Name() => $"{firstNames[rnd.Next(firstNames.Length)]} {lastNames[rnd.Next(lastNames.Length)]}";

        User MakeUser(string name, string email, string password, UserRole role, int monthsAgo) => new()
        {
            FullName = name,
            Email = email,
            PasswordHash = PasswordHasher.Hash(password),
            Role = role,
            Phone = $"+92 3{rnd.Next(10, 49)} {rnd.Next(1000000, 9999999)}",
            IsActive = rnd.Next(0, 12) != 0,
            CreatedAt = now.AddMonths(-monthsAgo).AddDays(-rnd.Next(0, 27)),
            LastLoginAt = now.AddHours(-rnd.Next(1, 240))
        };

        var newElectricians = new List<Electrician>();
        for (var i = 0; i < 14; i++)
        {
            var name = Name();
            var user = MakeUser(name, $"tech{i + 1}@electroscann.ai", "Electrician123!", UserRole.Electrician, rnd.Next(1, 14));
            var electrician = new Electrician
            {
                User = user,
                Specialty = specialties[rnd.Next(specialties.Length)],
                ExperienceYears = rnd.Next(2, 22),
                HourlyRate = rnd.Next(22, 68),
                City = cities[rnd.Next(cities.Length)],
                IsVerified = rnd.Next(0, 5) != 0,
                CertificationNumber = $"PK-ELC-{5000 + i * 53}",
                Rating = Math.Round(4.0 + rnd.NextDouble() * 1.0, 1),
                TotalReviews = rnd.Next(4, 90),
                TotalJobsCompleted = rnd.Next(6, 180),
                Bio = "Experienced field electrician focused on safe, documented and on-time delivery.",
                CreatedAt = user.CreatedAt
            };
            newElectricians.Add(electrician);
        }

        var newCompanies = new List<Company>();
        var companyNames = new[]
        {
            "Northline Electrical", "Sparq Infrastructure", "TerraVolt Contractors",
            "Crescent Power Works", "Lumen Grid Services"
        };
        foreach (var companyName in companyNames)
        {
            var user = MakeUser(companyName, $"{companyName.Split(' ')[0].ToLowerInvariant()}@electroscann.ai", "Company123!", UserRole.Company, rnd.Next(1, 15));
            newCompanies.Add(new Company
            {
                User = user,
                CompanyName = companyName,
                Industry = "Electrical Contracting",
                City = cities[rnd.Next(cities.Length)],
                IsVerified = rnd.Next(0, 4) != 0,
                RegistrationNumber = $"NTN-{900000 + rnd.Next(10000, 99999)}",
                Address = $"{rnd.Next(4, 90)} Grid Street",
                CreatedAt = user.CreatedAt
            });
        }

        var newClients = new List<User>();
        for (var i = 0; i < 20; i++)
        {
            newClients.Add(MakeUser(Name(), $"client{i + 1}@example.com", "Client123!", UserRole.Client, rnd.Next(0, 12)));
        }

        db.Electricians.AddRange(newElectricians);
        db.Companies.AddRange(newCompanies);
        db.Users.AddRange(newClients);
        db.SaveChanges();

        var allCompanies = db.Companies.ToList();
        var allElectricians = db.Electricians.ToList();
        var allClients = db.Users.Where(u => u.Role == UserRole.Client).ToList();
        var allUsers = db.Users.ToList();

        var jobTitles = new[]
        {
            "Distribution Board Replacement", "Industrial Wiring Audit", "Solar Rooftop Commissioning",
            "Warehouse Lighting Upgrade", "Smart Meter Integration", "Generator Servicing & Load Test",
            "Server Room Power Redundancy", "Apartment Earthing Improvement", "Factory Cable Tray Installation",
            "Retail Fit-out Electrical Package", "EV Fleet Charging Installation", "Fire Alarm Panel Replacement",
            "Cold Storage Power Upgrade", "Villa Full Rewire", "Office UPS Installation",
            "Street Lighting Retrofit", "Pump Station Control Panel", "School Block Rewiring"
        };

        var newJobs = new List<Job>();
        for (var i = 0; i < 18; i++)
        {
            var company = allCompanies[rnd.Next(allCompanies.Count)];
            newJobs.Add(new Job
            {
                CompanyId = company.Id,
                Title = jobTitles[i % jobTitles.Length],
                Description = "Scope covers survey, load calculation, materials, installation, testing and a signed handover report. " +
                              "Work must follow local wiring regulations and the client's safety standard.",
                Category = new[] { "Installation", "Maintenance", "Audit", "Upgrade", "Emergency" }[rnd.Next(5)],
                Location = cities[rnd.Next(cities.Length)],
                Budget = rnd.Next(1200, 15000),
                JobType = new[] { "Contract", "Full-time", "Consulting" }[rnd.Next(3)],
                Urgency = rnd.Next(0, 4) == 0 ? "High" : "Standard",
                Status = rnd.Next(0, 10) switch { 0 => JobStatus.Closed, 1 => JobStatus.InProgress, _ => JobStatus.Open },
                CreatedAt = now.AddDays(-rnd.Next(1, 40)),
                Deadline = now.AddDays(rnd.Next(5, 45))
            });
        }

        db.Jobs.AddRange(newJobs);
        db.SaveChanges();

        var allJobs = db.Jobs.ToList();
        var existingPairs = db.JobApplications.Select(a => new { a.JobId, a.ElectricianId }).ToList()
            .Select(p => (p.JobId, p.ElectricianId)).ToHashSet();

        var applications = new List<JobApplication>();
        var attempts = 0;
        while (applications.Count < 45 && attempts < 400)
        {
            attempts++;
            var job = allJobs[rnd.Next(allJobs.Count)];
            var electrician = allElectricians[rnd.Next(allElectricians.Count)];
            if (!existingPairs.Add((job.Id, electrician.Id))) continue;

            applications.Add(new JobApplication
            {
                JobId = job.Id,
                ElectricianId = electrician.Id,
                CoverLetter = "Available for a site visit this week. I can provide a materials schedule and weekly progress updates.",
                ProposedRate = Math.Round(job.Budget * (decimal)(0.72 + rnd.NextDouble() * 0.22), 0),
                Status = (ApplicationStatus)rnd.Next(0, 4),
                CreatedAt = job.CreatedAt.AddDays(rnd.Next(1, 5))
            });
        }

        db.JobApplications.AddRange(applications);

        var findings = new (string Category, string Finding, string Severity, string Recommendation)[]
        {
            ("Thermal", "Elevated termination temperature detected on a main lug.", "High", "Re-terminate and torque to specification."),
            ("Load", "Phase imbalance above 20% between outgoing ways.", "Moderate", "Redistribute single-phase loads across phases."),
            ("Insulation", "Insulation resistance trending below 20 MΩ.", "Moderate", "Re-test circuits and replace degraded cable runs."),
            ("Protection", "RCD test time at the upper limit of the permitted range.", "High", "Replace the protective device and re-test."),
            ("Earthing", "Earth continuity above the 1 Ω target.", "Moderate", "Improve the earth electrode and re-test."),
            ("Summary", "No critical anomalies detected.", "Info", "No action required until the next inspection.")
        };

        var scans = new List<AIScan>();
        for (var i = 0; i < 22; i++)
        {
            var score = rnd.Next(46, 98);
            var risk = score >= 85 ? RiskLevel.Low : score >= 68 ? RiskLevel.Moderate : score >= 50 ? RiskLevel.High : RiskLevel.Critical;
            var scan = new AIScan
            {
                UserId = allUsers[rnd.Next(allUsers.Count)].Id,
                Title = new[] { "Main board", "Sub-panel", "Riser cupboard", "Rooftop combiner", "Plant room board" }[rnd.Next(5)] + " — site " + (100 + i),
                ScanType = new[] { "Panel Health", "Thermal", "Load Analysis", "Insulation", "Earthing" }[rnd.Next(5)],
                HealthScore = score,
                RiskLevel = risk,
                Status = ScanStatus.Completed,
                Notes = "Automated inspection generated from measured readings and uploaded site images.",
                CreatedAt = now.AddDays(-rnd.Next(1, 55))
            };

            for (var f = 0; f < rnd.Next(2, 5); f++)
            {
                var item = findings[rnd.Next(findings.Length)];
                scan.Results.Add(new ScanResult
                {
                    Category = item.Category,
                    Finding = item.Finding,
                    Severity = item.Severity,
                    Recommendation = item.Recommendation
                });
            }

            scans.Add(scan);
        }

        db.AIScans.AddRange(scans);

        var plans = new (string Plan, decimal Amount)[]
        {
            ("Starter", 49m), ("Professional", 149m), ("Business", 399m), ("Enterprise", 899m)
        };

        var extraSubs = new List<Subscription>();
        foreach (var user in allUsers.Where(u => u.Role != UserRole.Admin).OrderBy(_ => rnd.Next()).Take(16))
        {
            var plan = plans[rnd.Next(plans.Length)];
            extraSubs.Add(new Subscription
            {
                UserId = user.Id,
                Plan = plan.Plan,
                Amount = plan.Amount,
                Status = rnd.Next(0, 8) == 0 ? SubscriptionStatus.Expired : SubscriptionStatus.Active,
                StartedAt = now.AddMonths(-rnd.Next(1, 10)),
                ExpiresAt = now.AddDays(rnd.Next(4, 120)),
                CreatedAt = now.AddMonths(-rnd.Next(1, 10))
            });
        }

        db.Subscriptions.AddRange(extraSubs);
        db.SaveChanges();

        var allSubs = db.Subscriptions.ToList();
        var payments = new List<Payment>();
        for (var i = 0; i < 40; i++)
        {
            var sub = allSubs[rnd.Next(allSubs.Count)];
            var date = now.AddDays(-rnd.Next(1, 230));
            payments.Add(new Payment
            {
                UserId = sub.UserId,
                SubscriptionId = sub.Id,
                Amount = sub.Amount,
                Currency = "USD",
                Status = rnd.Next(0, 14) == 0 ? PaymentStatus.Pending : PaymentStatus.Paid,
                Method = new[] { "Card", "Bank transfer", "Wallet" }[rnd.Next(3)],
                TransactionRef = $"TXN-{date:yyMMdd}-{rnd.Next(1000, 9999)}",
                PaymentDate = date,
                CreatedAt = date
            });
        }

        db.Payments.AddRange(payments);

        var reviews = new List<Review>();
        for (var i = 0; i < 18; i++)
        {
            reviews.Add(new Review
            {
                ReviewerId = allClients[rnd.Next(allClients.Count)].Id,
                ElectricianId = allElectricians[rnd.Next(allElectricians.Count)].Id,
                Rating = rnd.Next(0, 10) == 0 ? 4 : 5,
                Comment = "Clear communication, tidy work and a full test certificate on completion.",
                CreatedAt = now.AddDays(-rnd.Next(1, 90))
            });
        }

        db.Reviews.AddRange(reviews);

        var notifications = new List<Notification>();
        foreach (var user in allUsers.OrderBy(_ => rnd.Next()).Take(12))
        {
            notifications.Add(new Notification
            {
                UserId = user.Id,
                Title = "Weekly summary",
                Body = "Your workspace activity summary is ready.",
                Type = "info",
                IsRead = rnd.Next(0, 2) == 0,
                CreatedAt = now.AddDays(-rnd.Next(0, 6))
            });
        }

        db.Notifications.AddRange(notifications);
        db.SaveChanges();
    }
}
