using ErpEmployeeDbContext.Web.ViewModels;
using ERPEmployeeManagementMVC.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace ErpEmployeeDbContext.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly PasswordHasher<string> _passwordHasher;

        public AccountController(IHttpClientFactory httpClientFactory)//
        {
            _httpClientFactory = httpClientFactory;
            _passwordHasher = new PasswordHasher<string>();
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("MyAPI");

            // Backend expects exact key names (case-sensitive)
            var payload = new
            {
                fullName = model.FullName,
                email = model.Email.Trim().ToLower(), 
                password = model.Password,           
                mobileNumber = model.MobileNumber,
                address = model.Address,
                role = "Candidate"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync("api/auth/register", content);
            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                // Try to read backend error message
                try
                {
                    var jsonDoc = JsonDocument.Parse(responseContent);
                    var message = jsonDoc.RootElement.GetProperty("message").GetString();
                    ViewBag.Error = message ?? "Registration failed. Please try again.";
                }
                catch
                {
                    ViewBag.Error = "Registration failed. Please try again.";
                }

                return View(model);
            }

            TempData["Success"] = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult Login() => View();
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVm model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient("MyAPI");

            var payload = new
            {
                email = model.Email.Trim().ToLower(),
                password = model.Password // send plain password
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("api/auth/login", content);

            var responseContent = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid email or password";
                return View(model);
            }

            var jsonDoc = JsonDocument.Parse(responseContent);

            var token = jsonDoc.RootElement.GetProperty("token").GetString();
            var role = jsonDoc.RootElement.GetProperty("role").GetString();
            var userId = jsonDoc.RootElement.GetProperty("userId").GetInt32();

            HttpContext.Session.SetString("JWT", token);
            HttpContext.Session.SetString("Role", role);
            HttpContext.Session.SetString("UserId", userId.ToString());

            //return role switch
            //{
            //    "HR" => RedirectToAction("Technologies", "Hr"),
            //    "Employee" => RedirectToAction("Dashboard", "Employee"),
            //    _ => RedirectToAction("Dashboard", "Candidate")
            //};

            return role switch
            {
                "HR" => RedirectToAction("Dashboard", "Hr"),
                "Employee" => RedirectToAction("Dashboard", "Employee"),
                "Candidate" => RedirectToAction("Dashboard", "Candidate"),
                _ => RedirectToAction("Login", "Account")
            };
        }






        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
           
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }


    }
}