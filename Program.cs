using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=salesapp.db"));

var app = builder.Build();

// Auto-create database + seed sample data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.AddRange(
            new Product { Name = "Laptop", Price = 750, Stock = 15 },
            new Product { Name = "Telefoon", Price = 320, Stock = 25 },
            new Product { Name = "Printer", Price = 150, Stock = 10 }
        );
    }
    if (!db.Customers.Any())
    {
        db.Customers.AddRange(
            new Customer { Name = "Ahmed Cali", Phone = "0615551234", Address = "Muqdisho" },
            new Customer { Name = "Faadumo Xasan", Phone = "0615559876", Address = "Hargeysa" }
        );
    }
    db.SaveChanges();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
