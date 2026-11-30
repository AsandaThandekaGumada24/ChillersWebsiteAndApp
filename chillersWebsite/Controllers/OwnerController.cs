using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace chillersWebsite.Controllers
{
    public class OwnerController : Controller
    {
        private readonly ChillerDbContext _context;
        private readonly IPasswordHasher<Owner> _passwordHasher;   

        public OwnerController(ChillerDbContext context, IPasswordHasher<Owner> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new Owner());
            }

            var owner =  _context.tblOwner.Find(id);
            if (owner == null)
            {
                return NotFound();
            }

            return View(owner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Owner owner)
        {
            if (owner.OwnerNum == 0)
            {
                ModelState.Remove("Password");
            }

            bool emailExists = _context.tblOwner.Any(o => o.Email == owner.Email && o.OwnerNum != owner.OwnerNum);
            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email address is already in use by another staff member.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (owner.OwnerNum == 0)
                    {
                        // 1. Generate plain-text temporary password
                        string tempPassword = GenerateTemporaryPassword(8);

                        // 2. Hash the temporary password before storing in SQL Server
                        owner.Password = _passwordHasher.HashPassword(owner, tempPassword);
                        owner.IsFirstLogin = true;

                        _context.tblOwner.Add(owner);
                        _context.SaveChanges();

                        // Display the unhashed temporary password to the Admin once
                        TempData["SuccessMessage"] = $"Employee added successfully! Temporary Password: {tempPassword}";
                    }
                    else
                    {
                        var existingOwner = _context.tblOwner.Find(owner.OwnerNum);
                        if (existingOwner != null)
                        {
                            existingOwner.Firstname = owner.Firstname;
                            existingOwner.Lastname = owner.Lastname;
                            existingOwner.Email = owner.Email;
                            existingOwner.Postion = owner.Postion;

                            // Re-hash only if a new password was supplied
                            if (!string.IsNullOrWhiteSpace(owner.Password))
                            {
                                existingOwner.Password = _passwordHasher.HashPassword(existingOwner, owner.Password);
                                existingOwner.IsFirstLogin = false;
                            }

                            _context.SaveChanges();
                        }

                        TempData["SuccessMessage"] = "Employee details updated successfully.";
                    }

                    return RedirectToAction("ManageStaff", "Home");
                }
                catch (DbUpdateException ex)
                {
                    if (ex.InnerException != null && ex.InnerException.Message.Contains("UNIQUE KEY"))
                    {
                        ModelState.AddModelError("Email", "This email address is already in use by another staff member.");
                    }
                    else
                    {
                        ModelState.AddModelError("", "A database error occurred while saving. Please try again.");
                    }
                }
            }

            return View(owner);
        }
        private string GenerateTemporaryPassword(int length = 8)
        {
            const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz23456789!@#$";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private bool OwnerExists(int id)
        {
            return _context.tblOwner.Any(e => e.OwnerNum == id);
        }
    }
}

