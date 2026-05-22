using ERPEmployeeManagementMVC.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ================= Services =================
builder.Services.AddControllersWithViews();

// DB Context (optional, if needed for local DB)
builder.Services.AddDbContext<ERPEmployeeManagementMVC.Models.ErpEmployeeDbContext>(options
    => options.UseSqlServer(builder.Configuration.GetConnectionString("dbcs")));
// HttpClient for API calls
builder.Services.AddHttpClient("MyAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:5078/"); // API base URL
});

// Session setup
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Authentication (cookie-based)
builder.Services.AddAuthentication("MontcrestCookie")
    .AddCookie("MontcrestCookie", options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

// ================= Middleware =================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();



app.UseRouting();

// Session & Authentication
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();



// Default route: login page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();