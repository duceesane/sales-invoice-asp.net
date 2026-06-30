using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;

namespace SalesApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            ViewBag.ProductCount = await _context.Products.CountAsync();
            ViewBag.CustomerCount = await _context.Customers.CountAsync();
            ViewBag.SaleCount = await _context.Sales.CountAsync();

            var items = await _context.SaleItems.Select(i => new { i.Quantity, i.UnitPrice }).ToListAsync();
            ViewBag.TotalRevenue = items.Sum(i => i.Quantity * i.UnitPrice);
            return View();
        }
    }
}
