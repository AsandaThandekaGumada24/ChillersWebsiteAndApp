using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace chillersWebsite.Controllers
{
    [Authorize]
    public class ProductController : Controller
    {
        private readonly ChillerDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(ChillerDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        // GET: /Product
        public async Task<IActionResult> Index(int? storeId)
        {
            var productsQuery = _context.tblProducts.AsQueryable();

            // Investors only see products in their own stores
            if (User.IsInRole("Investor"))
            {
                var investNumClaim = User.FindFirst("InvestNum")?.Value;
                if (int.TryParse(investNumClaim, out int investNum))
                {
                    var allowedStoreIds = await _context.tblStore
                        .Where(s => s.InvestNum == investNum)
                        .Select(s => s.StoreNum)
                        .ToListAsync();

                    productsQuery = productsQuery.Where(p => p.StoreNum.HasValue && allowedStoreIds.Contains(p.StoreNum.Value));
                }
            }

            if (storeId.HasValue)
            {
                productsQuery = productsQuery.Where(p => p.StoreNum == storeId.Value);
                ViewBag.StoreId = storeId.Value;
            }

            // Pass store names to the view for display
            ViewBag.StoreNames = await _context.tblStore
                .ToDictionaryAsync(s => s.StoreNum, s => s.StoreName);

            var products = await productsQuery.ToListAsync();
            return View(products);
        }

        // GET: /Product/Edit/5 (or /Product/Edit to create)
        public async Task<IActionResult> Edit(int? id)
        {
            await PopulateStoresDropdownAsync();

            if (id == null || id == 0)
            {
                return View(new Product());
            }

            var product = await _context.tblProducts.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: /Product/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product)
        {
            if (ModelState.IsValid)
            {
                // Handle image upload if a file was selected
                if (product.ImageFile != null && product.ImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "products");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(product.ImageFile.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(fileStream);
                    }

                    product.ImageUrl = $"/images/products/{uniqueFileName}";
                }

                if (product.ProductNum == 0)
                {
                    _context.tblProducts.Add(product);
                    TempData["SuccessMessage"] = "Product added successfully.";
                }
                else
                {
                    var existing = await _context.tblProducts.FindAsync(product.ProductNum);
                    if (existing == null) return NotFound();

                    existing.Name = product.Name;
                    existing.Price = product.Price;
                    existing.StoreNum = product.StoreNum;

                    // Only overwrite ImageUrl if a new image was uploaded
                    if (!string.IsNullOrEmpty(product.ImageUrl))
                    {
                        existing.ImageUrl = product.ImageUrl;
                    }

                    TempData["SuccessMessage"] = "Product updated successfully.";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await PopulateStoresDropdownAsync();
            return View(product);
        }

        // POST: /Product/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.tblProducts.FindAsync(id);
            if (product != null)
            {
                // Remove image file from disk if it exists
                if (!string.IsNullOrEmpty(product.ImageUrl))
                {
                    var imagePath = Path.Combine(_env.WebRootPath, product.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.tblProducts.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateStoresDropdownAsync()
        {
            var storesQuery = _context.tblStore.AsQueryable();

            if (User.IsInRole("Investor"))
            {
                var investNumClaim = User.FindFirst("InvestNum")?.Value;
                if (int.TryParse(investNumClaim, out int investNum))
                {
                    storesQuery = storesQuery.Where(s => s.InvestNum == investNum);
                }
            }

            var stores = await storesQuery.ToListAsync();
            ViewBag.Stores = new SelectList(stores, "StoreNum", "StoreName");
        }
    }
}
