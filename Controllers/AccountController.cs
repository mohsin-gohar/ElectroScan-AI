using System.Security.Claims;
using Electroscann_ai.Data;
using Electroscann_ai.Models.ViewModels;
using Electroscann_ai.Services;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Models.Enums;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AppUser = ElectroScanAI.Models.Entities.User;

namespace Electroscann_ai.Controllers;

public class AccountController : Controller
{
    private readonly ElectroscannDbContext _db;

    public AccountController(ElectroscannDbContext db)
    {
        _db = db;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Portal");
        }

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null || !PasswordHasher.Verify(model.Password, user.PasswordHash))
        {
            ModelState.AddModelError(string.Empty, "Incorrect email or password. Please try again.");
            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(string.Empty, "This account is suspended. Please contact support.");
            return View(model);
        }

        user.LastLoginAt = DateTime.UtcNow;
        _db.ActivityLogs.Add(new ActivityLog
        {
            UserId = user.Id,
            Action = "Signed in",
            Details = "Web session started",
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        });
        await _db.SaveChangesAsync();

        await SignInAsync(user, model.RememberMe);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return user.Role == UserRole.Admin
            ? RedirectToAction("Index", "Dashboard")
            : RedirectToAction("Index", "Portal");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Portal");
        }

        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (model.Role == UserRole.Admin)
        {
            ModelState.AddModelError(nameof(model.Role), "Administrator accounts are provisioned internally.");
        }

        if (model.Role == UserRole.Company && string.IsNullOrWhiteSpace(model.CompanyName))
        {
            ModelState.AddModelError(nameof(model.CompanyName), "Company name is required for company accounts.");
        }

        var email = model.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new AppUser
        {
            FullName = model.FullName.Trim(),
            Email = email,
            Phone = model.Phone?.Trim(),
            Role = model.Role,
            PasswordHash = PasswordHasher.Hash(model.Password),
            CreatedAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow,
            IsActive = true
        };

        _db.Users.Add(user);

        if (model.Role == UserRole.Electrician)
        {
            _db.Electricians.Add(new Electrician
            {
                User = user,
                Specialty = string.IsNullOrWhiteSpace(model.Specialty) ? "General Electrical" : model.Specialty.Trim(),
                City = "—",
                Bio = "Newly registered electrician on ElectroScan AI.",
                CreatedAt = DateTime.UtcNow
            });
        }
        else if (model.Role == UserRole.Company)
        {
            _db.Companies.Add(new Company
            {
                User = user,
                CompanyName = model.CompanyName!.Trim(),
                CreatedAt = DateTime.UtcNow
            });
        }

        _db.Notifications.Add(new Notification
        {
            User = user,
            Title = "Welcome to ElectroScan AI",
            Body = "Complete your profile to unlock AI scans, job matching and verified badges.",
            Type = "success",
            CreatedAt = DateTime.UtcNow
        });

        _db.ActivityLogs.Add(new ActivityLog
        {
            User = user,
            Action = "Account created",
            Details = $"Registered as {model.Role}",
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString()
        });

        await _db.SaveChangesAsync();
        await SignInAsync(user, rememberMe: false);

        TempData["Success"] = "Your account is ready. Welcome to ElectroScan AI.";
        return RedirectToAction("Index", "Portal");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private async Task SignInAsync(AppUser user, bool rememberMe)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString()),
            new("initials", user.Initials)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(rememberMe ? 24 * 14 : 8)
            });
    }
}
