using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Auth;

namespace Meals.Web.Controllers;

public class AdminAuthController(IHttpClientFactory httpClientFactory, IConfiguration configuration) : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true && !string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
        {
            return RedirectToAction("Index", "AdminDashboard");
        }
        return View(new LoginRequest());
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginRequest model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = httpClientFactory.CreateClient();
        var apiBase = configuration["ApiBaseUrl"] ?? "https://localhost:7108";
        client.BaseAddress = new Uri(apiBase);

        var response = await client.PostAsJsonAsync("api/admin/auth/login", new
        {
            email = model.Email,
            password = model.Password
        });

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var result = await response.Content.ReadFromJsonAsync<LoginApiResponse>();
        if (result is null || string.IsNullOrEmpty(result.Token))
        {
            ModelState.AddModelError(string.Empty, "Invalid login response.");
            return View(model);
        }

        if (!string.Equals(result.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(string.Empty, "Admin access only.");
            return View(model);
        }

        HttpContext.Session.SetString("JwtToken", result.Token);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.UserId.ToString()),
            new(ClaimTypes.Name, result.FullName ?? result.Email ?? "Admin"),
            new(ClaimTypes.Email, result.Email ?? model.Email),
            new(ClaimTypes.Role, result.Role ?? "ADMIN")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return RedirectToAction("Index", "AdminDashboard");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Remove("JwtToken");
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login", "AdminAuth");
    }

    private sealed class LoginApiResponse
    {
        public string? Token { get; set; }
        public int UserId { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
    }
}
