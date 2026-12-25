using Microsoft.AspNetCore.Mvc;
using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace chillersWebsite.Controllers
{
    [Authorize (Roles = "Super Admin,Admin,Investor")]
    public class StoreController : Controller
    {
        private readonly ChillerDbContext _context;

        public StoreController(ChillerDbContext context)
        {
            _context = context;
        }

        private int? GetCurrentInvestorId()
        {
            var claim = User.FindFirst("InvestNum")?.Value;
            return int.TryParse(claim, out int id) ? id : null;
        }

        // GET: /Store/Index
        public async Task<IActionResult> Index()
        {
            var query = _context.tblStore.AsQueryable();

            if (User.IsInRole("Investor"))
            {
                var investorId = GetCurrentInvestorId();
                if (investorId == null)
                {
                    return Forbid();
                }

                // Filter to ONLY this investor's stores
                query = query.Where(s => s.InvestNum == investorId.Value);
            }

            var stores = await query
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
            var isInvestor = User.IsInRole("Investor");
            var currentInvestorId = GetCurrentInvestorId();

            if (!isInvestor)
            {
                await LoadInvestorsDropdown();
            }

            if (id == null || id == 0)
            {
                var newStore = new Store();
                if (isInvestor && currentInvestorId.HasValue)
                {
                    newStore.InvestNum = currentInvestorId.Value;
                }
                return View(newStore);
            }

            var store = await _context.tblStore.FindAsync(id);
            if (store == null)
            {
                return NotFound();
            }

            // Prevent an investor from editing another investor's store
            if (isInvestor && store.InvestNum != currentInvestorId)
            {
                return Forbid();
            }

            return View(store);
        }
        // POST: /Store/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Store store)
        {
            var isInvestor = User.IsInRole("Investor");
            var currentInvestorId = GetCurrentInvestorId();

            // Force investor ownership so it cannot be tampered with via form fields
            if (isInvestor)
            {
                if (!currentInvestorId.HasValue)
                {
                    return Forbid();
                }
                store.InvestNum = currentInvestorId.Value;
            }

            if (ModelState.IsValid)
            {
                if (store.StoreNum == 0)
                {
                    _context.tblStore.Add(store);
                    TempData["SuccessMessage"] = "Store added successfully!";
                }
                else
                {
                    var existing = await _context.tblStore.AsNoTracking()
                        .FirstOrDefaultAsync(s => s.StoreNum == store.StoreNum);

                    if (existing == null)
                    {
                        return NotFound();
                    }

                    if (isInvestor && existing.InvestNum != currentInvestorId)
                    {
                        return Forbid();
                    }

                    _context.tblStore.Update(store);
                    TempData["SuccessMessage"] = "Store updated successfully!";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            if (!isInvestor)
            {
                await LoadInvestorsDropdown();
            }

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
                if (User.IsInRole("Investor") && store.InvestNum != GetCurrentInvestorId())
                {
                    return Forbid();
                }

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
