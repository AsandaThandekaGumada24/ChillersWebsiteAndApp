using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace chillersWebsite.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly ChillerDbContext _context;

        public OrderController(ChillerDbContext context)
        {
            _context = context;
        }
        // GET: /Order
        public async Task<IActionResult> Index()
        {
            var orders = await _context.tblOrders
                .OrderByDescending(o => o.OrderNum)
                .ToListAsync();

            // Map item counts per order
            ViewBag.ItemCounts = await _context.tbltems
                .GroupBy(i => i.OrderNum)
                .ToDictionaryAsync(g => g.Key, g => g.Sum(i => i.Quantity));

            // Map chiller emails for display
            ViewBag.ChillerEmails = await _context.tblChillers
                .ToDictionaryAsync(c => c.ChillerNum, c => c.Email);

            return View(orders);
        }

        // GET: /Order/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.tblOrders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var items = await _context.tbltems
                .Where(i => i.OrderNum == id)
                .ToListAsync();

            ViewBag.Items = items;
            ViewBag.ChillerEmail = await _context.tblChillers
                .Where(c => c.ChillerNum == order.ChillerNum)
                .Select(c => c.Email)
                .FirstOrDefaultAsync() ?? $"Chiller #{order.ChillerNum}";

            ViewBag.ProductNames = await _context.tblProducts
                .ToDictionaryAsync(p => p.ProductNum, p => p.Name);

            ViewBag.Products = new SelectList(
                await _context.tblProducts.Select(p => new
                {
                    p.ProductNum,
                    Display = $"{p.Name} (R {p.Price:N2})"
                }).ToListAsync(),
                "ProductNum",
                "Display"
            );

            return View(order);
        }

        // GET: /Order/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Chillers = new SelectList(
                await _context.tblChillers.ToListAsync(),
                "ChillerNum",
                "Email"
            );

            return View(new Order { Status = "Pending", TotalAmount = 0m });
        }

        // POST: /Order/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order)
        {
            if (ModelState.IsValid)
            {
                order.TotalAmount = 0m;
                if (string.IsNullOrWhiteSpace(order.Status))
                {
                    order.Status = "Pending";
                }

                _context.tblOrders.Add(order);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Order #{order.OrderNum} created. Add items below.";
                return RedirectToAction(nameof(Details), new { id = order.OrderNum });
            }

            ViewBag.Chillers = new SelectList(
                await _context.tblChillers.ToListAsync(),
                "ChillerNum",
                "Email"
            );
            return View(order);
        }

        // POST: /Order/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int orderNum, string status)
        {
            var order = await _context.tblOrders.FindAsync(orderNum);
            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Order #{orderNum} status updated to {status}.";
            return RedirectToAction(nameof(Details), new { id = orderNum });
        }

        // POST: /Order/AddItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(int orderNum, int productNum, int quantity)
        {
            if (quantity < 1)
            {
                TempData["ErrorMessage"] = "Quantity must be at least 1.";
                return RedirectToAction(nameof(Details), new { id = orderNum });
            }

            var product = await _context.tblProducts.FindAsync(productNum);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Selected product was not found.";
                return RedirectToAction(nameof(Details), new { id = orderNum });
            }

            var item = new Item
            {
                OrderNum = orderNum,
                ProductNum = productNum,
                Quantity = quantity,
                PriceAtPurchase = product.Price
            };

            _context.tbltems.Add(item);
            await _context.SaveChangesAsync();

            await RecalculateOrderTotalAsync(orderNum);

            TempData["SuccessMessage"] = $"Added {quantity}x {product.Name} to Order #{orderNum}.";
            return RedirectToAction(nameof(Details), new { id = orderNum });
        }

        // POST: /Order/DeleteItem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteItem(int itenNum, int orderNum)
        {
            var item = await _context.tbltems.FindAsync(itenNum);
            if (item != null)
            {
                _context.tbltems.Remove(item);
                await _context.SaveChangesAsync();
                await RecalculateOrderTotalAsync(orderNum);

                TempData["SuccessMessage"] = "Item removed and order total updated.";
            }

            return RedirectToAction(nameof(Details), new { id = orderNum });
        }

        // POST: /Order/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var items = await _context.tbltems.Where(i => i.OrderNum == id).ToListAsync();
            if (items.Any())
            {
                _context.tbltems.RemoveRange(items);
            }

            var order = await _context.tblOrders.FindAsync(id);
            if (order != null)
            {
                _context.tblOrders.Remove(order);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Order #{id} deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task RecalculateOrderTotalAsync(int orderNum)
        {
            var order = await _context.tblOrders.FindAsync(orderNum);
            if (order != null)
            {
                var total = await _context.tbltems
                    .Where(i => i.OrderNum == orderNum)
                    .SumAsync(i => (decimal?)i.PriceAtPurchase * i.Quantity) ?? 0m;

                order.TotalAmount = total;
                await _context.SaveChangesAsync();
            }
        }
    }
}
