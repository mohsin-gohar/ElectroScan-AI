using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Electroscann_ai.Services;

namespace Electroscann_ai.Data;

public static class DbSeeder
{
    public static void Seed(ElectroscannDbContext db)
    {
        if (db.Users.Any())
        {
            return;
        }

        var rnd = new Random(731);
        var now = DateTime.UtcNow;

        User MakeUser(string name, string email, string password, UserRole role, int monthsAgo, string phone, bool active = true) => new()
        {
            FullName = name,
            Email = email,
            PasswordHash = PasswordHasher.Hash(password),
            Role = role,
            Phone = phone,
            IsActive = active,
            CreatedAt = now.AddMonths(-monthsAgo).AddDays(-rnd.Next(0, 24)),
            LastLoginAt = now.AddHours(-rnd.Next(1, 72))
        };

        var admin = MakeUser("Ayesha Khan", "admin@electroscann.ai", "Admin123!", UserRole.Admin, 16, "+92 300 1122334");
        var bilal = MakeUser("Bilal Ahmed", "electrician@electroscann.ai", "Electrician123!", UserRole.Electrician, 11, "+92 321 5566778");
        var voltCore = MakeUser("VoltCore Engineering", "company@electroscann.ai", "Company123!", UserRole.Company, 13, "+92 42 35771234");
        var sana = MakeUser("Sana Malik", "client@electroscann.ai", "Client123!", UserRole.Client, 8, "+92 333 9988776");

        var electricianUsers = new[]
        {
            bilal,
            MakeUser("Hamza Iqbal", "hamza.iqbal@electroscann.ai", "Electrician123!", UserRole.Electrician, 10, "+92 301 2233445"),
            MakeUser("Usman Tariq", "usman.tariq@electroscann.ai", "Electrician123!", UserRole.Electrician, 9, "+92 345 6677889"),
            MakeUser("Zain Abbas", "zain.abbas@electroscann.ai", "Electrician123!", UserRole.Electrician, 7, "+92 313 4455667"),
            MakeUser("Farhan Siddiqui", "farhan.s@electroscann.ai", "Electrician123!", UserRole.Electrician, 6, "+92 322 7788990"),
            MakeUser("Imran Sheikh", "imran.sheikh@electroscann.ai", "Electrician123!", UserRole.Electrician, 5, "+92 336 1122445"),
            MakeUser("Danish Raza", "danish.raza@electroscann.ai", "Electrician123!", UserRole.Electrician, 4, "+92 303 9988112", false),
            MakeUser("Ali Nawaz", "ali.nawaz@electroscann.ai", "Electrician123!", UserRole.Electrician, 3, "+92 315 5544332")
        };

        var companyUsers = new[]
        {
            voltCore,
            MakeUser("GridWorks Solutions", "ops@gridworks.io", "Company123!", UserRole.Company, 12, "+92 21 34567890"),
            MakeUser("Meridian Power Systems", "hello@meridianpower.com", "Company123!", UserRole.Company, 10, "+92 51 2233445"),
            MakeUser("Apex Electrical Co.", "contact@apexelectric.co", "Company123!", UserRole.Company, 8, "+92 42 9988776")
        };

        var clientUsers = new[]
        {
            sana,
            MakeUser("Ahmed Raza", "ahmed.raza@gmail.com", "Client123!", UserRole.Client, 7, "+92 300 7788991"),
            MakeUser("Maria Javed", "maria.javed@gmail.com", "Client123!", UserRole.Client, 6, "+92 321 4455661"),
            MakeUser("Hira Shah", "hira.shah@gmail.com", "Client123!", UserRole.Client, 6, "+92 333 1122331"),
            MakeUser("Faisal Butt", "faisal.butt@outlook.com", "Client123!", UserRole.Client, 5, "+92 345 6677001"),
            MakeUser("Nadia Aslam", "nadia.aslam@gmail.com", "Client123!", UserRole.Client, 4, "+92 301 9988001"),
            MakeUser("Omar Farooq", "omar.farooq@gmail.com", "Client123!", UserRole.Client, 3, "+92 313 5566771"),
            MakeUser("Rabia Noor", "rabia.noor@gmail.com", "Client123!", UserRole.Client, 2, "+92 322 3344551"),
            MakeUser("Kamran Yousaf", "kamran.yousaf@gmail.com", "Client123!", UserRole.Client, 1, "+92 336 8899001")
        };

        var users = new List<User> { admin };
        users.AddRange(electricianUsers);
        users.AddRange(companyUsers);
        users.AddRange(clientUsers);
        db.Users.AddRange(users);
        db.SaveChanges();

        // ---------------------------------------------------------------- profiles
        var electricianSpecs = new (string Specialty, int Years, decimal Rate, string City, bool Verified, string Bio)[]
        {
            ("Industrial & Commercial", 12, 45m, "Lahore", true, "Lead electrician for 400A+ service upgrades, motor control panels and factory power distribution."),
            ("Smart Home Automation", 8, 38m, "Karachi", true, "KNX and Zigbee certified. Full villa rewiring, scene programming and energy monitoring."),
            ("Solar & Battery Storage", 9, 52m, "Islamabad", true, "Hybrid inverter installation, net-metering approvals and battery bank commissioning."),
            ("Panel Diagnostics", 6, 34m, "Lahore", true, "Thermal imaging, insulation testing and load balancing for commercial buildings."),
            ("EV Charging Infrastructure", 5, 41m, "Karachi", false, "Tier 2 AC chargers, load management and dedicated circuit installation."),
            ("Fire & Safety Systems", 11, 47m, "Rawalpindi", true, "Emergency lighting, fire alarm integration and periodic compliance testing."),
            ("Residential Wiring", 3, 26m, "Faisalabad", false, "New-build wiring, DB replacements and fault finding for homes."),
            ("Data Centre Power", 10, 58m, "Islamabad", true, "Redundant UPS feeds, PDU balancing and precise power reporting for server rooms.")
        };

        var electricians = new List<Electrician>();
        for (var i = 0; i < electricianUsers.Length; i++)
        {
            var spec = electricianSpecs[i % electricianSpecs.Length];
            electricians.Add(new Electrician
            {
                User = electricianUsers[i],
                Specialty = spec.Specialty,
                ExperienceYears = spec.Years,
                HourlyRate = spec.Rate,
                City = spec.City,
                Bio = spec.Bio,
                IsVerified = spec.Verified,
                CertificationNumber = $"PK-ELC-{4100 + i * 37}",
                Rating = Math.Round(4.2 + rnd.NextDouble() * 0.8, 1),
                TotalReviews = rnd.Next(8, 64),
                TotalJobsCompleted = rnd.Next(12, 140),
                CreatedAt = electricianUsers[i].CreatedAt
            });
        }

        var companySpecs = new (string Name, string Industry, string City, string Website, bool Verified)[]
        {
            ("VoltCore Engineering", "Industrial Contracting", "Lahore", "https://voltcore.example.com", true),
            ("GridWorks Solutions", "Power Infrastructure", "Karachi", "https://gridworks.example.com", true),
            ("Meridian Power Systems", "Renewable Energy", "Islamabad", "https://meridian.example.com", true),
            ("Apex Electrical Co.", "Commercial Fit-out", "Faisalabad", "https://apex.example.com", false)
        };

        var companies = new List<Company>();
        for (var i = 0; i < companyUsers.Length; i++)
        {
            var spec = companySpecs[i];
            companies.Add(new Company
            {
                User = companyUsers[i],
                CompanyName = spec.Name,
                Industry = spec.Industry,
                City = spec.City,
                Website = spec.Website,
                IsVerified = spec.Verified,
                RegistrationNumber = $"NTN-{771200 + i * 941}",
                Address = $"{12 + i * 7} Industrial Avenue, {spec.City}",
                CreatedAt = companyUsers[i].CreatedAt
            });
        }

        db.Electricians.AddRange(electricians);
        db.Companies.AddRange(companies);
        db.SaveChanges();

        // -------------------------------------------------------------------- jobs
        var jobSpecs = new (int Company, string Title, string Category, string Location, decimal Budget, string Type, string Urgency, JobStatus Status, int DaysAgo)[]
        {
            (0, "400A Industrial Panel Upgrade", "Panel Upgrade", "Lahore", 4800m, "Contract", "High", JobStatus.Open, 2),
            (0, "Factory Motor Control Panel Rebuild", "Industrial", "Lahore", 7600m, "Contract", "Standard", JobStatus.InProgress, 9),
            (1, "Commercial Lighting Retrofit — 12 Floors", "Lighting", "Karachi", 12400m, "Contract", "Standard", JobStatus.Open, 4),
            (1, "Data Centre Power Audit & Load Report", "Audit", "Karachi", 3200m, "Consulting", "High", JobStatus.Open, 1),
            (2, "Solar Inverter & Battery Installation", "Solar", "Islamabad", 8900m, "Contract", "High", JobStatus.Open, 3),
            (2, "EV Charger Rollout — 8 Bays", "EV Charging", "Islamabad", 5400m, "Contract", "Standard", JobStatus.InProgress, 12),
            (3, "Smart Home Rewiring — 3 Bed Villa", "Residential", "Faisalabad", 2600m, "Contract", "Standard", JobStatus.Open, 6),
            (3, "Apartment Block Distribution Board Replacement", "Panel Upgrade", "Faisalabad", 4100m, "Contract", "Standard", JobStatus.Closed, 22),
            (0, "Emergency Generator Changeover Panel", "Industrial", "Lahore", 3900m, "Contract", "High", JobStatus.Open, 5)
        };

        var jobs = jobSpecs.Select((spec, index) => new Job
        {
            Company = companies[spec.Company],
            Title = spec.Title,
            Description = "We are looking for a certified electrician to deliver this scope to specification. " +
                          "The work includes a site survey, load calculation, materials schedule, installation, testing and a signed handover report. " +
                          "All work must comply with local wiring regulations and our internal safety standard.",
            Category = spec.Category,
            Location = spec.Location,
            Budget = spec.Budget,
            JobType = spec.Type,
            Urgency = spec.Urgency,
            Status = spec.Status,
            CreatedAt = now.AddDays(-spec.DaysAgo),
            Deadline = now.AddDays(30 - spec.DaysAgo + index)
        }).ToList();

        db.Jobs.AddRange(jobs);
        db.SaveChanges();

        // ------------------------------------------------------------- applications
        var coverLetters = new[]
        {
            "I have delivered 14 similar installations over the last three years and can mobilise within 48 hours.",
            "Certified for industrial distribution work with a full set of calibrated test equipment.",
            "I can provide a detailed materials schedule and a fixed completion timeline with weekly progress photos.",
            "Available for a site visit this week. My last three projects were completed ahead of schedule."
        };

        var applications = new List<JobApplication>();
        var pairs = new HashSet<(int Job, int Electrician)>();
        for (var i = 0; i < 20; i++)
        {
            var jobIndex = rnd.Next(0, jobs.Count);
            var electricianIndex = rnd.Next(0, electricians.Count);
            if (!pairs.Add((jobIndex, electricianIndex))) continue;

            applications.Add(new JobApplication
            {
                Job = jobs[jobIndex],
                Electrician = electricians[electricianIndex],
                CoverLetter = coverLetters[rnd.Next(coverLetters.Length)],
                ProposedRate = Math.Round(jobs[jobIndex].Budget * (decimal)(0.75 + rnd.NextDouble() * 0.2), 0),
                Status = (ApplicationStatus)rnd.Next(0, 4),
                CreatedAt = jobs[jobIndex].CreatedAt.AddDays(rnd.Next(1, 4))
            });
        }

        db.JobApplications.AddRange(applications);
        db.SaveChanges();

        // ------------------------------------------------------------------- scans
        var scanSpecs = new (string Title, string Type, int Health, RiskLevel Risk, int UserIndex, int DaysAgo)[]
        {
            ("Main distribution board — Block A", "Panel Health", 92, RiskLevel.Low, 9, 1),
            ("Rooftop solar combiner box", "Solar Array", 78, RiskLevel.Moderate, 9, 3),
            ("Warehouse sub-panel inspection", "Panel Health", 54, RiskLevel.High, 1, 5),
            ("Server room UPS feed", "Load Analysis", 88, RiskLevel.Low, 6, 7),
            ("Villa kitchen circuit review", "Residential", 64, RiskLevel.Moderate, 10, 9),
            ("Factory MCC thermal scan", "Thermal", 41, RiskLevel.Critical, 1, 12),
            ("EV charger circuit check", "Load Analysis", 83, RiskLevel.Low, 7, 15),
            ("Apartment riser earthing test", "Earthing", 72, RiskLevel.Moderate, 11, 18),
            ("Lighting circuit insulation test", "Insulation", 95, RiskLevel.Low, 12, 21),
            ("Generator changeover inspection", "Panel Health", 58, RiskLevel.High, 2, 24)
        };

        var findingLibrary = new (string Category, string Finding, string Severity, string Recommendation)[]
        {
            ("Thermal", "Loose neutral terminal detected on phase L2 (ΔT 18°C above baseline).", "High", "Re-terminate the conductor and torque to manufacturer specification."),
            ("Load", "Phase imbalance of 26% between L1 and L3.", "Moderate", "Redistribute single-phase loads across phases to within 10%."),
            ("Insulation", "Insulation resistance below 1 MΩ on one outgoing circuit.", "High", "Isolate the circuit and inspect for damaged cable insulation."),
            ("Protection", "No RCD protection on socket circuits.", "Critical", "Install 30 mA RCD protection to comply with wiring regulations."),
            ("Earthing", "Earth continuity reading 1.8 Ω, above the 1.0 Ω target.", "Moderate", "Improve the earth electrode and re-test continuity."),
            ("Thermal", "No thermal anomalies detected across all terminations.", "Info", "No action required. Next inspection in 12 months."),
            ("Load", "Connected load is within 68% of board capacity.", "Info", "Capacity headroom is healthy for planned expansion."),
            ("Protection", "Breaker trip curve does not match motor inrush current.", "Moderate", "Replace with a motor-rated D-curve device."),
            ("Wiring", "Cable routing passes within 40 mm of a hot water pipe.", "Moderate", "Re-route the cable or add thermal insulation sleeving.")
        };

        var scans = new List<AIScan>();
        foreach (var spec in scanSpecs)
        {
            var scan = new AIScan
            {
                User = users[spec.UserIndex],
                Title = spec.Title,
                ScanType = spec.Type,
                HealthScore = spec.Health,
                RiskLevel = spec.Risk,
                Status = ScanStatus.Completed,
                Notes = "Automated inspection generated from uploaded site images and measured readings.",
                CreatedAt = now.AddDays(-spec.DaysAgo),
                ImageUrl = null
            };

            var findings = spec.Risk == RiskLevel.Low ? 3 : 4;
            for (var f = 0; f < findings; f++)
            {
                var item = findingLibrary[(spec.DaysAgo + f * 3) % findingLibrary.Length];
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
        db.SaveChanges();

        // ------------------------------------------------------------ subscriptions
        var plans = new (string Plan, decimal Amount)[]
        {
            ("Starter", 49m), ("Professional", 149m), ("Business", 399m), ("Enterprise", 899m)
        };

        var subscriptions = new List<Subscription>();
        foreach (var user in users.Where(u => u.Role != UserRole.Admin).Take(14))
        {
            var plan = plans[rnd.Next(plans.Length)];
            subscriptions.Add(new Subscription
            {
                User = user,
                Plan = plan.Plan,
                Amount = plan.Amount,
                Status = rnd.Next(0, 10) < 8 ? SubscriptionStatus.Active : SubscriptionStatus.Trial,
                StartedAt = now.AddMonths(-rnd.Next(1, 9)),
                ExpiresAt = now.AddDays(rnd.Next(5, 90)),
                CreatedAt = now.AddMonths(-rnd.Next(1, 9))
            });
        }

        db.Subscriptions.AddRange(subscriptions);
        db.SaveChanges();

        // ------------------------------------------------------------------ payments
        var payments = new List<Payment>();
        for (var month = 7; month >= 0; month--)
        {
            var count = 4 + rnd.Next(0, 4);
            for (var i = 0; i < count; i++)
            {
                var sub = subscriptions[rnd.Next(subscriptions.Count)];
                var date = now.AddMonths(-month).AddDays(rnd.Next(0, 26));
                if (date > now) date = now.AddDays(-rnd.Next(0, 3));

                payments.Add(new Payment
                {
                    User = sub.User,
                    Subscription = sub,
                    Amount = sub.Amount,
                    Currency = "USD",
                    Status = rnd.Next(0, 12) == 0 ? PaymentStatus.Pending : PaymentStatus.Paid,
                    Method = rnd.Next(0, 3) switch { 0 => "Card", 1 => "Bank transfer", _ => "Wallet" },
                    TransactionRef = $"TXN-{date:yyMMdd}-{rnd.Next(1000, 9999)}",
                    PaymentDate = date,
                    CreatedAt = date
                });
            }
        }

        db.Payments.AddRange(payments);
        db.SaveChanges();

        // ------------------------------------------------------------------ messages
        var messages = new List<Message>
        {
            new() { Sender = sana, Receiver = bilal, Subject = "Kitchen circuit quote", Body = "Hi Bilal, could you review the kitchen circuit plan and confirm a date for the site visit? Happy to share the drawings.", CreatedAt = now.AddHours(-6) },
            new() { Sender = bilal, Receiver = sana, Subject = "Re: Kitchen circuit quote", Body = "Thanks Sana. I can visit on Thursday between 10am and 12pm. I will bring the insulation tester and a thermal camera.", IsRead = true, CreatedAt = now.AddHours(-4) },
            new() { Sender = voltCore, Receiver = bilal, Subject = "Panel upgrade — shortlisted", Body = "Your profile has been shortlisted for the 400A panel upgrade. Please confirm your availability for a kick-off call.", CreatedAt = now.AddHours(-20) },
            new() { Sender = bilal, Receiver = voltCore, Subject = "Re: Panel upgrade", Body = "Available tomorrow after 3pm. I have attached my method statement and calibration certificates.", IsRead = true, CreatedAt = now.AddHours(-18) },
            new() { Sender = admin, Receiver = bilal, Subject = "Verification approved", Body = "Your certification documents have been verified. Your profile now carries the verified badge.", CreatedAt = now.AddDays(-2) },
            new() { Sender = sana, Receiver = admin, Subject = "Invoice copy request", Body = "Could you send a copy of last month's invoice for my records?", CreatedAt = now.AddDays(-3) }
        };

        db.Messages.AddRange(messages);

        var notifications = new List<Notification>
        {
            new() { User = admin, Title = "New contact message", Body = "A new enquiry arrived from the marketing site.", Type = "info", CreatedAt = now.AddHours(-2) },
            new() { User = admin, Title = "Revenue target", Body = "Monthly recurring revenue is up 18% versus last month.", Type = "success", CreatedAt = now.AddHours(-9) },
            new() { User = admin, Title = "Pending applications", Body = "Several job applications are awaiting review.", Type = "warning", CreatedAt = now.AddDays(-1) },
            new() { User = bilal, Title = "New job match", Body = "A panel upgrade in Lahore matches your specialty.", Type = "info", CreatedAt = now.AddHours(-5) },
            new() { User = bilal, Title = "Application viewed", Body = "VoltCore Engineering viewed your application.", Type = "success", CreatedAt = now.AddDays(-1) },
            new() { User = voltCore, Title = "3 new applicants", Body = "Your lighting retrofit job received new applications.", Type = "info", CreatedAt = now.AddHours(-3) },
            new() { User = sana, Title = "Scan report ready", Body = "Your panel health report is available to download.", Type = "success", CreatedAt = now.AddHours(-8) },
            new() { User = sana, Title = "Message from Bilal", Body = "Bilal replied to your kitchen circuit enquiry.", Type = "info", CreatedAt = now.AddHours(-4) }
        };

        db.Notifications.AddRange(notifications);

        // ------------------------------------------------------------------- reviews
        var reviews = new List<Review>
        {
            new() { Reviewer = sana, Electrician = electricians[0], Rating = 5, Comment = "Clean work, clear explanation and finished ahead of schedule.", CreatedAt = now.AddDays(-11) },
            new() { Reviewer = clientUsers[1], Electrician = electricians[0], Rating = 5, Comment = "Excellent panel work. Documentation was thorough.", CreatedAt = now.AddDays(-26) },
            new() { Reviewer = clientUsers[2], Electrician = electricians[1], Rating = 4, Comment = "Great automation setup, slight delay on the final handover.", CreatedAt = now.AddDays(-8) },
            new() { Reviewer = clientUsers[3], Electrician = electricians[2], Rating = 5, Comment = "Solar install was flawless and the monitoring app works perfectly.", CreatedAt = now.AddDays(-17) },
            new() { Reviewer = clientUsers[4], Electrician = electricians[3], Rating = 5, Comment = "Found a loose neutral that two other electricians missed.", CreatedAt = now.AddDays(-5) },
            new() { Reviewer = clientUsers[5], Electrician = electricians[5], Rating = 4, Comment = "Professional and well equipped. Would hire again.", CreatedAt = now.AddDays(-30) }
        };

        db.Reviews.AddRange(reviews);

        // -------------------------------------------------------------- calculations
        var calculations = new List<WireCalculation>
        {
            new() { User = sana, LoadWatts = 3500, Voltage = 230, DistanceMeters = 18, Phase = "Single", WireSizeMm2 = 4, VoltageDropPercent = 1.9, RecommendedBreaker = 20, CreatedAt = now.AddDays(-2) },
            new() { User = sana, LoadWatts = 7200, Voltage = 230, DistanceMeters = 32, Phase = "Single", WireSizeMm2 = 10, VoltageDropPercent = 2.6, RecommendedBreaker = 40, CreatedAt = now.AddDays(-12) },
            new() { User = bilal, LoadWatts = 45000, Voltage = 400, DistanceMeters = 60, Phase = "Three", WireSizeMm2 = 25, VoltageDropPercent = 1.4, RecommendedBreaker = 80, CreatedAt = now.AddDays(-6) }
        };

        db.WireCalculations.AddRange(calculations);

        var rates = new List<MarketRate>
        {
            new() { Item = "Socket point installation", Unit = "per point", Rate = 18m, Region = "Lahore", UpdatedAt = now.AddDays(-3) },
            new() { Item = "Lighting circuit", Unit = "per circuit", Rate = 42m, Region = "Lahore", UpdatedAt = now.AddDays(-3) },
            new() { Item = "Distribution board replacement", Unit = "per board", Rate = 320m, Region = "Karachi", UpdatedAt = now.AddDays(-5) },
            new() { Item = "Panel upgrade (400A)", Unit = "per project", Rate = 4200m, Region = "National", UpdatedAt = now.AddDays(-5) },
            new() { Item = "EV charger installation", Unit = "per bay", Rate = 480m, Region = "Islamabad", UpdatedAt = now.AddDays(-8) },
            new() { Item = "Thermal inspection", Unit = "per site", Rate = 260m, Region = "National", UpdatedAt = now.AddDays(-8) },
            new() { Item = "Solar commissioning", Unit = "per kW", Rate = 110m, Region = "National", UpdatedAt = now.AddDays(-10) },
            new() { Item = "Emergency call-out", Unit = "per hour", Rate = 65m, Region = "Karachi", UpdatedAt = now.AddDays(-10) }
        };

        db.MarketRates.AddRange(rates);

        var contacts = new List<ContactMessage>
        {
            new() { Name = "Tariq Mehmood", Email = "tariq@brightsteel.pk", Phone = "+92 300 4433221", Subject = "Enterprise rollout for 4 sites", MessageBody = "We operate four industrial sites and would like a quote for panel audits and predictive maintenance.", CreatedAt = now.AddHours(-3) },
            new() { Name = "Leena Park", Email = "leena@northwind.io", Phone = "+1 415 555 0112", Subject = "API access", MessageBody = "Does the platform expose an API for pushing scan results into our CMMS?", CreatedAt = now.AddDays(-1) },
            new() { Name = "Hassan Ali", Email = "hassan.ali@gmail.com", Subject = "Residential inspection", MessageBody = "I need an inspection for a newly purchased apartment before we move in.", CreatedAt = now.AddDays(-2) },
            new() { Name = "Priya Raman", Email = "priya@solargrid.co", Subject = "Partner programme", MessageBody = "We install solar across three cities and would like to join as a verified company.", CreatedAt = now.AddDays(-4), IsRead = true },
            new() { Name = "Daniel Osei", Email = "daniel@voltline.africa", Subject = "Pricing question", MessageBody = "Which plan supports unlimited scan reports and team seats?", CreatedAt = now.AddDays(-5), IsRead = true }
        };

        db.ContactMessages.AddRange(contacts);

        var logs = new List<ActivityLog>
        {
            new() { User = admin, Action = "Signed in", Details = "Administrator session started", IpAddress = "203.0.113.24", CreatedAt = now.AddMinutes(-42) },
            new() { User = bilal, Action = "Applied to job", Details = "400A Industrial Panel Upgrade", IpAddress = "203.0.113.51", CreatedAt = now.AddHours(-5) },
            new() { User = voltCore, Action = "Posted a job", Details = "Data Centre Power Audit & Load Report", IpAddress = "203.0.113.18", CreatedAt = now.AddHours(-7) },
            new() { User = sana, Action = "Generated AI scan", Details = "Main distribution board — Block A", IpAddress = "203.0.113.77", CreatedAt = now.AddHours(-9) },
            new() { User = admin, Action = "Updated user", Details = "Changed role for Zain Abbas", IpAddress = "203.0.113.24", CreatedAt = now.AddDays(-1) },
            new() { User = bilal, Action = "Completed job", Details = "Apartment Block Distribution Board Replacement", IpAddress = "203.0.113.51", CreatedAt = now.AddDays(-2) },
            new() { User = admin, Action = "Verified company", Details = "Meridian Power Systems", IpAddress = "203.0.113.24", CreatedAt = now.AddDays(-3) },
            new() { User = sana, Action = "Payment received", Details = "Professional plan renewal", IpAddress = "203.0.113.77", CreatedAt = now.AddDays(-4) },
            new() { User = admin, Action = "Exported report", Details = "Monthly revenue summary", IpAddress = "203.0.113.24", CreatedAt = now.AddDays(-5) },
            new() { User = bilal, Action = "Updated profile", Details = "Added solar certification", IpAddress = "203.0.113.51", CreatedAt = now.AddDays(-6) }
        };

        db.ActivityLogs.AddRange(logs);
        db.SaveChanges();

        DbVolumeSeeder.Seed(db);
    }
}
