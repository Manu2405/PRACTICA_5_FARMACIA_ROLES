using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PRACTICA_5_WEB_3.Data;
using PRACTICA_5_WEB_3.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configurar DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configurar Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Configuración de contraseñas
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;

    // Configuración de usuario
    options.User.RequireUniqueEmail = true;

    // Configuración de login
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;

    // Configuración de lockout
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configurar autenticación con cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    // IMPORTANTE: Permitir redirección
    options.ReturnUrlParameter = "returnUrl";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // Primero autenticación
app.UseAuthorization();  // Luego autorización

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Crear roles y usuario admin por defecto
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await CreateRolesAndAdminAsync(services);
}

app.Run();

async Task CreateRolesAndAdminAsync(IServiceProvider serviceProvider)
{
    try
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // Crear roles
        string[] roleNames = { "Admin", "Farmaceutico", "Cajero", "Cliente" };

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
                Console.WriteLine($"Rol {roleName} creado exitosamente");
            }
        }

        // Crear usuario admin por defecto
        var adminEmail = "admin@farmacia.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                Nombre = "Admin",
                Apellido = "Sistema",
                EmailConfirmed = true,
                FechaRegistro = DateTime.Now,
                IsActive = true
            };

            var result = await userManager.CreateAsync(adminUser, "Admin123!");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine("Usuario Admin creado exitosamente");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Error al crear admin: {error.Description}");
                }
            }
        }

        // ========== CREAR USUARIO FARMACÉUTICO ==========
        var farmaceuticoEmail = "farmaceutico@farmacia.com";
        var farmaceuticoUser = await userManager.FindByEmailAsync(farmaceuticoEmail);

        if (farmaceuticoUser == null)
        {
            farmaceuticoUser = new ApplicationUser
            {
                UserName = farmaceuticoEmail,
                Email = farmaceuticoEmail,
                Nombre = "Carlos",
                Apellido = "López",
                EmailConfirmed = true,
                FechaRegistro = DateTime.Now,
                IsActive = true
            };

            var result = await userManager.CreateAsync(farmaceuticoUser, "Farma123!");
            // Contraseña: Farma123! (F mayúscula, minúsculas, número y símbolo)

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(farmaceuticoUser, "Farmaceutico");
                Console.WriteLine("Usuario Farmacéutico creado exitosamente");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Error al crear farmacéutico: {error.Description}");
                }
            }
        }

        // ========== CREAR USUARIO CAJERO ==========
        var cajeroEmail = "cajero@farmacia.com";
        var cajeroUser = await userManager.FindByEmailAsync(cajeroEmail);

        if (cajeroUser == null)
        {
            cajeroUser = new ApplicationUser
            {
                UserName = cajeroEmail,
                Email = cajeroEmail,
                Nombre = "María",
                Apellido = "García",
                EmailConfirmed = true,
                FechaRegistro = DateTime.Now,
                IsActive = true
            };

            var result = await userManager.CreateAsync(cajeroUser, "Cajero123!");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(cajeroUser, "Cajero");
                Console.WriteLine("Usuario Cajero creado exitosamente");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Error al crear cajero: {error.Description}");
                }
            }
        }

        // ========== CREAR USUARIO CLIENTE ==========
        var clienteEmail = "cliente@farmacia.com";
        var clienteUser = await userManager.FindByEmailAsync(clienteEmail);

        if (clienteUser == null)
        {
            clienteUser = new ApplicationUser
            {
                UserName = clienteEmail,
                Email = clienteEmail,
                Nombre = "Juan",
                Apellido = "Pérez",
                EmailConfirmed = true,
                FechaRegistro = DateTime.Now,
                IsActive = true
            };

            var result = await userManager.CreateAsync(clienteUser, "Cliente123!");

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(clienteUser, "Cliente");
                Console.WriteLine("Usuario Cliente creado exitosamente");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    Console.WriteLine($"Error al crear cliente: {error.Description}");
                }
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error en creación de roles: {ex.Message}");
    }
}