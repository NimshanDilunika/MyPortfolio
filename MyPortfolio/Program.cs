using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using MyPortfolio.Data;
using MyPortfolio.Services;

var builder = WebApplication.CreateBuilder(args);

// Register MVC controllers with views
builder.Services.AddControllersWithViews();

// Register Cookie Authentication for Admin Portal
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.AccessDeniedPath = "/Admin/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// Register Email Service
builder.Services.AddScoped<IEmailService, EmailService>();

// Register SQL Server DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Portfolio Services
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IPortfolioAdminService, PortfolioAdminService>();

var app = builder.Build();

// Run DB Auto-creation and Initial Seeding (never drop existing data)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        await DbInitializer.SeedAsync(context, app.Configuration);
        Console.WriteLine("[DB] Database initialized and seeded successfully.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Database initialization/seeding encountered an error.");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[DB ERROR] {ex.Message}");
        if (ex.InnerException != null)
        {
            Console.WriteLine($"[DB INNER ERROR] {ex.InnerException.Message}");
        }
        Console.ResetColor();
    }
}

// Configure HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();