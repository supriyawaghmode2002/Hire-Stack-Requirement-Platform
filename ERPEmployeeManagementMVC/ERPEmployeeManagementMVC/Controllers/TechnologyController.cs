using ERPEmployeeManagementmvc.Models;
using ERPEmployeeManagementMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ERPEmployeeManagementMVC.Controllers
{
    public class TechnologyController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _environment;

        public TechnologyController(IHttpClientFactory httpClientFactory,
                                    IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _environment = environment;
        }

        // ================= SESSION CHECK =================
        private bool IsEmployeeLoggedIn()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrWhiteSpace(role) &&
                   role.Equals("Employee", StringComparison.OrdinalIgnoreCase);
        }

        private void AddJwtToken(HttpClient client)
        {
            var token = HttpContext.Session.GetString("JWT");
            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        // ================= TECHNOLOGY LIST =================
        public async Task<IActionResult> Index()
        {
            if (!IsEmployeeLoggedIn())
                return RedirectToAction("Login", "Account");

            var client = _httpClientFactory.CreateClient("MyAPI");
            AddJwtToken(client);

            var response = await client.GetAsync("api/technology");

            if (!response.IsSuccessStatusCode)
                return View(new List<Technology>());

            var json = await response.Content.ReadAsStringAsync();

            var technologies = JsonSerializer.Deserialize<List<Technology>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(technologies ?? new List<Technology>());
        }

        // ================= CREATE (GET) =================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ================= CREATE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Technology technology)
        {
            if (!ModelState.IsValid)
                return View(technology);

            var client = _httpClientFactory.CreateClient("MyAPI");
            AddJwtToken(client);

            var json = JsonSerializer.Serialize(technology);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("api/technology", content);

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Unable to create technology.");
                return View(technology);
            }

            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE =================
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient("MyAPI");
            AddJwtToken(client);

            await client.DeleteAsync($"api/technology/{id}");

            return RedirectToAction(nameof(Index));
        }

        // ================= APPLY (GET) =================
        [HttpGet]
        public IActionResult Apply(int technologyId)
        {
            if (!IsEmployeeLoggedIn())
                return RedirectToAction("Login", "Account");

            var userIdString = HttpContext.Session.GetString("UserId");
            int userId = string.IsNullOrEmpty(userIdString)
                ? 0
                : Convert.ToInt32(userIdString);

            var model = new JobApplication
            {
                TechnologyId = technologyId,
                UserId = userId,
                AppliedOn = DateTime.Now
            };

            return View("Apply", model);
        }

        // ================= APPLY (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(JobApplication model, IFormFile resume)
        {
            if (!IsEmployeeLoggedIn())
                return RedirectToAction("Login", "Account");

            if (resume == null || resume.Length == 0)
            {
                ModelState.AddModelError("", "Please upload a resume.");
                return View("Apply", model);
            }

            var uploadPath = Path.Combine(_environment.WebRootPath, "resumes");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = $"{Guid.NewGuid()}_{resume.FileName}";
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await resume.CopyToAsync(stream);
            }

            var payload = new
            {
                UserId = model.UserId,
                TechnologyId = model.TechnologyId,
                ResumePath = $"/resumes/{fileName}"
            };

            var client = _httpClientFactory.CreateClient("MyAPI");
            AddJwtToken(client);

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await client.PostAsync("api/application/apply", content);

            TempData["Success"] = response.IsSuccessStatusCode
                ? "Applied successfully!"
                : "Application submission failed.";

            return RedirectToAction(nameof(MyApplications));
        }

        // ================= MY APPLICATIONS =================
        [HttpGet]
        public async Task<IActionResult> MyApplications()
        {
            if (!IsEmployeeLoggedIn())
                return RedirectToAction("Login", "Account");

            var userId = HttpContext.Session.GetString("UserId");

            var client = _httpClientFactory.CreateClient("MyAPI");
            AddJwtToken(client);

            var response = await client.GetAsync($"api/application/user/{userId}");

            if (!response.IsSuccessStatusCode)
                return View(new List<Application>());

            var json = await response.Content.ReadAsStringAsync();

            var applications = JsonSerializer.Deserialize<List<Application>>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(applications ?? new List<Application>());
        }
    }
}