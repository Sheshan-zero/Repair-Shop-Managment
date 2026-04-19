using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using RepairShopManagement.Data;
using RepairShopManagement.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews(options =>
{
    var policy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.LogoutPath = "/Identity/Account/Logout";
    options.AccessDeniedPath = "/Identity/Account/Login";
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        Console.WriteLine("Starting migration...");
        var context = services.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
        Console.WriteLine("Migration completed!");

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

        // Seed Roles
        var roles = new[] { "Admin", "Technician", "Receptionist" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Seed Admin User
        var adminEmail = "admin@repairshop.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new ApplicationUser { UserName = adminEmail, Email = adminEmail, FullName = "System Admin" };
            await userManager.CreateAsync(adminUser, "Admin@123");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        // Seed Technician User
        var techEmail = "tech@repairshop.com";
        if (await userManager.FindByEmailAsync(techEmail) == null)
        {
            var techUser = new ApplicationUser { UserName = techEmail, Email = techEmail, FullName = "John Technician" };
            await userManager.CreateAsync(techUser, "Tech@123");
            await userManager.AddToRoleAsync(techUser, "Technician");
        }

        // Seed Receptionist User
        var recEmail = "reception@repairshop.com";
        if (await userManager.FindByEmailAsync(recEmail) == null)
        {
            var recUser = new ApplicationUser { UserName = recEmail, Email = recEmail, FullName = "Jane Receptionist" };
            await userManager.CreateAsync(recUser, "Reception@123");
            await userManager.AddToRoleAsync(recUser, "Receptionist");
        }

        // Seed Default Shop Settings
        if (!context.ShopSettings.Any())
        {
            context.ShopSettings.Add(new ShopSettings
            {
                ShopName = "RepairApp",
                Address = "123 Tech Street, Silicon Valley, CA",
                Phone = "555-100-2000",
                Email = "info@repairshop.com",
                TaxRate = 0,
                DefaultServiceCharge = 50.00m,
                InvoicePrefix = "INV",
                CurrencySymbol = "Rs."
            });
            await context.SaveChangesAsync();
        }

        // Seed Sample Data (if empty)
        if (!context.Suppliers.Any())
        {
            var supplier = new Supplier { Name = "Global Parts Co.", Email = "sales@globalparts.com", Phone = "1-800-PARTS" };
            context.Suppliers.Add(supplier);
            await context.SaveChangesAsync();

            context.SpareParts.AddRange(
                new SparePart { Name = "iPhone 13 Screen", Category = "Screen", Price = 85.00m, StockQuantity = 10, SupplierId = supplier.Id },
                new SparePart { Name = "MacBook Pro Battery", Category = "Battery", Price = 120.00m, StockQuantity = 3, SupplierId = supplier.Id },
                new SparePart { Name = "USB-C Port Assembly", Category = "Board", Price = 25.00m, StockQuantity = 25, SupplierId = supplier.Id }
            );
            await context.SaveChangesAsync();
        }

        if (!context.Customers.Any())
        {
            var techUser = await userManager.FindByEmailAsync("tech@repairshop.com");
            var adminUser = await userManager.FindByEmailAsync("admin@repairshop.com");

            var c1 = new Customer { FullName = "Alice Smith", Email = "alice@example.com", PhoneNumber = "555-0101" };
            var c2 = new Customer { FullName = "Bob Jones", Email = "bob@example.com", PhoneNumber = "555-0202" };
            context.Customers.AddRange(c1, c2);
            await context.SaveChangesAsync();

            var d1 = new Device { CustomerId = c1.Id, Brand = "Apple", Model = "iPhone 13", DeviceType = "Phone", SerialNumber = "SN123456" };
            var d2 = new Device { CustomerId = c2.Id, Brand = "Dell", Model = "XPS 15", DeviceType = "Laptop", SerialNumber = "DL789012" };
            context.Devices.AddRange(d1, d2);
            await context.SaveChangesAsync();

            var j1 = new RepairJob 
            { 
                DeviceId = d1.Id, 
                TechnicianId = techUser?.Id,
                ProblemDescription = "Cracked screen and battery draining fast.", 
                Status = "In Progress",
                EstimatedCost = 150.00m,
                CreatedAt = DateTime.UtcNow.AddDays(-2)
            };
            var j2 = new RepairJob 
            { 
                DeviceId = d2.Id, 
                TechnicianId = adminUser?.Id,
                ProblemDescription = "Laptop not turning on. Suspect motherboard issue.", 
                Status = "Received",
                EstimatedCost = 300.00m,
                CreatedAt = DateTime.UtcNow.AddHours(-5)
            };
            context.RepairJobs.AddRange(j1, j2);
            await context.SaveChangesAsync();

            // Add some notes
            context.RepairNotes.AddRange(
                new RepairNote { RepairJobId = j1.Id, AuthorId = techUser?.Id, Note = "Received the device. Front glass completely shattered.", Type = "Diagnosis", CreatedAt = DateTime.UtcNow.AddDays(-2) },
                new RepairNote { RepairJobId = j1.Id, AuthorId = techUser?.Id, Note = "Status changed from \"Received\" to \"In Progress\"", Type = "Status Change", CreatedAt = DateTime.UtcNow.AddDays(-1) }
            );
            await context.SaveChangesAsync();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error during startup: {ex}");
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while upgrading the database.");
    }
}

Console.WriteLine("Starting app...");
app.Run();
