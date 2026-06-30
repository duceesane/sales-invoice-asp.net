using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesApp.Data;
using SalesApp.Models;

namespace SalesApp.Controllers
{
    public class SalesController : Controller
    {
        private readonly AppDbContext _context;
        public SalesController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var sales = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Items).ThenInclude(i => i.Product)
                .OrderByDescending(s => s.Date)
                .ToListAsync();
            return View(sales);
        }

        public async Task<IActionResult> Details(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (sale == null) return NotFound();
            return View(sale);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _context.Customers.OrderBy(c => c.Name).ToListAsync();
            ViewBag.Products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int CustomerId, int[] ProductId, int[] Quantity)
        {
            if (CustomerId == 0 || ProductId == null || ProductId.Length == 0)
            {
                ModelState.AddModelError("", "Fadlan dooro macmiil iyo ugu yaraan hal alaab.");
                ViewBag.Customers = await _context.Customers.OrderBy(c => c.Name).ToListAsync();
                ViewBag.Products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
                return View();
            }

            var sale = new Sale { CustomerId = CustomerId, Date = DateTime.Now };

            for (int i = 0; i < ProductId.Length; i++)
            {
                if (ProductId[i] == 0 || Quantity[i] <= 0) continue;
                var product = await _context.Products.FindAsync(ProductId[i]);
                if (product == null) continue;

                sale.Items.Add(new SaleItem
                {
                    ProductId = product.Id,
                    Quantity = Quantity[i],
                    UnitPrice = product.Price
                });

                product.Stock -= Quantity[i];
            }

            if (sale.Items.Count == 0)
            {
                ModelState.AddModelError("", "Fadlan geli alaabo sax ah iyo tirooyin sax ah.");
                ViewBag.Customers = await _context.Customers.OrderBy(c => c.Name).ToListAsync();
                ViewBag.Products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
                return View();
            }

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();
            TempData["Msg"] = "Iibka si guul leh ayaa loo diiwaan geliyay.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.Customer)
                .Include(s => s.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (sale == null) return NotFound();
            return View(sale);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sale = await _context.Sales.Include(s => s.Items).FirstOrDefaultAsync(s => s.Id == id);
            if (sale != null)
            {
                _context.Sales.Remove(sale);
                await _context.SaveChangesAsync();
            }
            TempData["Msg"] = "Iibka waa la tirtiray.";
            return RedirectToAction(nameof(Index));
        }
    }
}
