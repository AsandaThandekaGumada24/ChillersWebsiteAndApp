using Microsoft.AspNetCore.Mvc;
using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace chillersWebsite.Controllers
{
    [Authorize]
    public class StoreController : Controller
    {
        private readonly ChillerDbContext _context;

        public StoreController(ChillerDbContext context)
        {
            _context = context;
        }

        // GET: /Store/Index
        public async Task<IActionResult> Index()
        {
            var stores = await _context.tblStore
                .Select(s => new
                {
                    Store = s,
                    InvestorName = _context.tblInvestors
                        .Where(i => i.InvestNum == s.InvestNum)
                        .Select(i => i.FirstName + " " + i.Lastname)
                        .FirstOrDefault() ?? "Unassigned"
                })
                .ToListAsync();

            ViewBag.InvestorNames = stores.ToDictionary(x => x.Store.StoreNum, x => x.InvestorName);
            return View(stores.Select(x => x.Store).ToList());
        }

        // GET: /Store/Edit/{id?} (Handles both Add and Edit)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            await LoadInvestorsDropdown();

            if (id == null || id == 0)
            {
                return View(new Store());
            }

            var store = await _context.tblStore.FindAsync(id);
            if (store == null)
            {
                return NotFound();
            }

            return View(store);
        }

        // POST: /Store/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Store store)
        {
            if (ModelState.IsValid)
            {
                if (store.StoreNum == 0)
                {
                    _context.tblStore.Add(store);
                    TempData["SuccessMessage"] = "Store added successfully!";
                }
                else
                {
                    _context.tblStore.Update(store);
                    TempData["SuccessMessage"] = "Store updated successfully!";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            await LoadInvestorsDropdown();
            return View(store);
        }

        // POST: /Store/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var store = await _context.tblStore.FindAsync(id);
            if (store != null)
            {
                _context.tblStore.Remove(store);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Store removed successfully.";
            }

            return RedirectToAction("Index");
        }

        private async Task LoadInvestorsDropdown()
        {
            var investors = await _context.tblInvestors
                .Select(i => new
                {
                    i.InvestNum,
                    FullName = i.FirstName + " " + i.Lastname + " (" + i.Email + ")"
                })
                .ToListAsync();

            ViewBag.Investors = new SelectList(investors, "InvestNum", "FullName");
        }

    }
}
