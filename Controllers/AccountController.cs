using ElectroScanAI.Data;
using ElectroScanAI.Models;
using ElectroScanAI.Models.Enums;
using ElectroScanAI.Models.ViewModels;
using ElectroScanAI.Models.Entities;
using ElectroScanAI.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ElectroScanAI.Controllers
{
    public class AccountController : Controller
    {
        private readonly ElectroscannDbContext _context;
        public AccountController(ElectroscannDbContext context) { _context = context; }

        [HttpGet, AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost, AllowAnonymous, EnableRateLimiting("auth")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email);
            if (user == null || !user.IsActive || !PasswordHasher.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, new AuthenticationProperties { IsPersistent = model.RememberMe });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);

            return user.Role switch
            {
                UserRole.Admin => RedirectToAction("Index", "Dashboard"),
                UserRole.Electrician => RedirectToAction("Index", "Electrician"),
                UserRole.Company => RedirectToAction("Index", "Company"),
                _ => RedirectToAction("Index", "Client")
            };
        }

        [HttpGet, AllowAnonymous]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost, AllowAnonymous, EnableRateLimiting("auth")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "Email already in use.");
                return View(model);
            }

            var role = Enum.TryParse<UserRole>(model.Role, true, out var r) ? r : UserRole.Client;
            if (role == UserRole.Admin) role = UserRole.Client; // prevent self-admin

            var user = new User
            {
                FullName = model.FullName.Trim(),
                Email = model.Email.Trim().ToLowerInvariant(),
                PasswordHash = PasswordHasher.Hash(model.Password),
                Role = role
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            if (role == UserRole.Electrician)
                _context.Electricians.Add(new Electrician { UserId = user.Id });
            if (role == UserRole.Company)
                _context.Companies.Add(new Company { UserId = user.Id, CompanyName = model.FullName.Trim() + " Co." });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Account created. Please sign in.";
            return RedirectToAction("Login");
        }

        [HttpPost, Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet, AllowAnonymous]
        public IActionResult AccessDenied() => View();
    }

    public class RegisterViewModel
    {
        [Required, StringLength(120)] public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress] public string Email { get; set; } = string.Empty;
        [Required, MinLength(6)] public string Password { get; set; } = string.Empty;
        [Required, Compare("Password")] public string ConfirmPassword { get; set; } = string.Empty;
        [Required] public string Role { get; set; } = "Client";
    }
}
