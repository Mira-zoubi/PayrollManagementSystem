using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalarySlipCalc.Data;

var builder = WebApplication.CreateBuilder(args);

// =====================
// MVC + Identity UI
// =====================
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// =====================
// Database (Identity)
// =====================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

// =====================
// AUTHENTICATION + AUTHORIZATION
// =====================
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
.AddRoles<IdentityRole>()               // enable role-based authorization
.AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// =====================
// SEED ROLES + ADMIN
// =====================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<ApplicationDbContext>();

    db.Database.Migrate();              // REQUIRED for Identity

    await SeedRolesAndAdminAsync(services);
}

// =====================
// MIDDLEWARE PIPELINE
// =====================
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔐 Authentication & Authorization
app.UseAuthentication();    // who is the user
app.UseAuthorization();     // what they are allowed to do

// =====================
// ROUTES
// =====================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages(); // Identity pages (Login / Register)

app.Run();

// =====================
// ROLE + ADMIN SEEDING
// =====================
async Task SeedRolesAndAdminAsync(IServiceProvider services)
{
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Admin", "HR", "Employee" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    string adminEmail = "admin@salary.com";
    string adminPassword = "Admin@123";

    var admin = await userManager.FindByEmailAsync(adminEmail);

    if (admin == null)
    {
        admin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        await userManager.CreateAsync(admin, adminPassword);
        await userManager.AddToRoleAsync(admin, "Admin");
    }
}
