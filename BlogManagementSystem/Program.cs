using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using BlogManagementSystem.Data;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı Bağlantısı (SQL Server + LocalDB)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity Konfigürasyonu
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    // Parola Gereksinimleri
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    // Kullanıcı Ayarları
    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// MVC Servisleri
builder.Services.AddControllersWithViews();

// Cookies Konfigürasyonu
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

// Rolleri Oluştur
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roleNames = { "Admin", "Writer", "User" };
    foreach (var roleName in roleNames)
    {
        var roleExists = await roleManager.RoleExistsAsync(roleName);
        if (!roleExists)
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }
}

// Middleware Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
  // ← PUT ve DELETE için
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseHttpMethodOverride();
app.UseRouting();

// Authentication ve Authorization
app.UseAuthentication();
app.UseAuthorization();

// Route Konfigürasyonu (Areas ÖNCE)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();