using Dlrs25WebApp.App_Start;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.DependencyInjection; 
using System;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers().AddNewtonsoftJson();
//builder.WebHost.UseUrls("http://103.159.73.219:8037");

// Add MVC services (Controllers + Views)
builder.Services.AddControllersWithViews();

// ? Add Session Support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Auto-expire after 30 min idle
    options.Cookie.HttpOnly = true;                 // Prevent client-side script access
    options.Cookie.IsEssential = true;              // Required for GDPR compliance
});

// ? HttpContextAccessor for accessing HttpContext outside of controllers
builder.Services.AddHttpContextAccessor();

// ? Cookie-based Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Case/UserLogin";
        options.LogoutPath = "/Case/Logout";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60); // Session timeout
        options.SlidingExpiration = true;                  // Reset timer on activity
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // Use "Always" in production if HTTPS
    });

// ? Authorization (add policies if needed)
builder.Services.AddAuthorization();

// ? JSON options (optional, to customize serialization depth or case)
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.MaxDepth = 64;
    options.JsonSerializerOptions.PropertyNamingPolicy = null; // PascalCase instead of camelCase
});

// ? Register custom services
builder.Services.AddScoped<LmsProcessAccess>();
builder.Services.AddScoped<Dlrs25WebApp.app_start.EmailService>();


// Add other services or repositories here...

var app = builder.Build();

// ? Configure middleware pipeline

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts(); // Adds Strict-Transport-Security header
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ? Session BEFORE Auth
app.UseSession();

// ? Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();



// ? Endpoint routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
