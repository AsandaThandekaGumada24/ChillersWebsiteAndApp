using chillersWebsite.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using chillersWebsite.DAL;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace chillersWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ChillerDbContext _context;
<<<<<<< HEAD
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher<Owner> _passwordHasher;


        public HomeController(ChillerDbContext context, IPasswordHasher<Owner> passwordHasher, IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
=======
        private readonly IPasswordHasher<Owner> _passwordHasher;


        public HomeController(ChillerDbContext context, IPasswordHasher<Owner> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
>>>>>>> 2fe88181585ef6cc33a731e087893af72b6b92a1
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail))
            {
                return RedirectToAction("Login");
            }

            var currentUser = _context.tblOwner.FirstOrDefault(u => u.Email == userEmail);
            if (currentUser == null)
            {
                return NotFound();
            }

            return View(currentUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Owner updatedUser)
        {
            var userEmail = User.Identity?.Name;
            var currentUser = _context.tblOwner.FirstOrDefault(u => u.Email == userEmail);

            if (currentUser == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                currentUser.Firstname = updatedUser.Firstname;
                currentUser.Lastname = updatedUser.Lastname;

                // If user entered a new password, update it and clear the IsFirstLogin flag
                if (!string.IsNullOrWhiteSpace(updatedUser.Password))
                {
                    currentUser.Password = updatedUser.Password;
                    currentUser.IsFirstLogin = false;
                }

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Your profile details were updated successfully.";

                return RedirectToAction("Profile");
            }

            return View(currentUser);
        }
        // Super Admin Management Page
        [HttpGet]
        [AllowAnonymous]

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(Owner updatedUser)
        {
            var userEmail = User.Identity?.Name;
            var currentUser = _context.tblOwner.FirstOrDefault(u => u.Email == userEmail);

            if (currentUser == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                currentUser.Firstname = updatedUser.Firstname;
                currentUser.Lastname = updatedUser.Lastname;

                // If user entered a new password, update it and clear the IsFirstLogin flag
                if (!string.IsNullOrWhiteSpace(updatedUser.Password))
                {
                    currentUser.Password = updatedUser.Password;
                    currentUser.IsFirstLogin = false;
                }

                _context.SaveChanges();
                TempData["SuccessMessage"] = "Your profile details were updated successfully.";

                return RedirectToAction("Profile");
            }

            return View(currentUser);
        }
        // Super Admin Management Page
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Index()
        {
            return View();

        }

        public IActionResult ManageStaff()
        {

            var manageStaff = _context.tblOwner.ToList();
            return View(manageStaff);

        }

        public IActionResult Rentdue()
        {
            return View();

        }

        // View and manage the people using the platform (renting) to sell their goods
        public IActionResult ManageInvestor()
        {
            var investorData = _context.tblInvestors
        .Select(i => new InvestorRentalViewModel
        {
            InvestorNum = i.InvestNum,
            Firstname = i.FirstName,
            Lastname = i.Lastname,
            Email = i.Email,
            StoreCount = _context.tblStore.Count(s => s.InvestNum == i.InvestNum)
        })
        .ToList();

            return View(investorData);
        }

        // Manage The Application (Mobile App)
        public IActionResult ManageApp()
        {
            return View();
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View(new Owner());
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Verify(Owner user)
        {
            var adminUser = _context.tblOwner.FirstOrDefault(u => u.Email == user.Email);

            if (adminUser != null)
            {
                bool isPasswordValid = false;

                try
                {
                    // 1. Check if the stored password matches the hashed format
                    var passwordResult = _passwordHasher.VerifyHashedPassword(adminUser, adminUser.Password, user.Password);
                    if (passwordResult == PasswordVerificationResult.Success || passwordResult == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        isPasswordValid = true;
                    }
                }
                catch
                {
                    // Catch hash format exception if old password is plain text
                    isPasswordValid = false;
                }

                // 2. Legacy Fallback: Direct string match for plain-text accounts
                if (!isPasswordValid && adminUser.Password == user.Password)
                {
                    isPasswordValid = true;

                    // Automatically upgrade plain-text password to a hash in SQL Server
                    adminUser.Password = _passwordHasher.HashPassword(adminUser, user.Password);
                    _context.SaveChanges();
                }

                // 3. Proceed with authentication if valid
                if (isPasswordValid)
                {
                    TempData["UserName"] = adminUser.Email;

                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, adminUser.Email),
                new Claim(ClaimTypes.Role, adminUser.Postion ?? "Staff")
            };

                    var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);

                    await HttpContext.SignInAsync(
                        IdentityConstants.ApplicationScheme,
                        new ClaimsPrincipal(claimsIdentity)
                    );

                    if (adminUser.IsFirstLogin)
                    {
                        TempData["WarningMessage"] = "Please update your initial temporary password before continuing.";
                        return RedirectToAction("Edit", "Owner", new { id = adminUser.OwnerNum });
                    }

                    return RedirectToAction("Index", "Home");
                }
            }

            TempData["ErrorMessage"] = "Invalid email or password";
            return RedirectToAction("Login");
        }
<<<<<<< HEAD
        [HttpGet]
        [AllowAnonymous] // Allows testing without requiring a staff login
        public async Task<IActionResult> MockPayment(int investorId)
        {
            var investor = await _context.tblInvestors.FirstOrDefaultAsync(i => i.InvestNum == investorId);
            if (investor == null)
            {
                return NotFound();
            }

            var storeCount = await _context.tblStore.CountAsync(s => s.InvestNum == investorId);

            var model = new InvestorRentalViewModel
            {
                InvestorNum = investor.InvestNum,
                Firstname = investor.FirstName,
                Lastname = investor.Lastname,
                Email = investor.Email,
                StoreCount = storeCount,
                IsRentPaid = investor.IsRentPaid,
                LastPaymentDate = investor.LastPaymentDate
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessMockPayment(int investorId, string cardHolderName, string simulatedOutcome)
        {
            var investor = await _context.tblInvestors.FirstOrDefaultAsync(i => i.InvestNum == investorId);
            if (investor == null)
            {
                return NotFound();
            }

            if (simulatedOutcome == "Success")
            {
                investor.IsRentPaid = true;
                investor.LastPaymentDate = DateTime.Now;
                investor.PaymentReference = $"MOCK-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Mock payment detected for {investor.FirstName} {investor.Lastname} (Ref: {investor.PaymentReference}).";
                return RedirectToAction("ManageInvestor");
            }

            TempData["ErrorMessage"] = "Simulated payment declined. Investor rent status remains Unpaid.";
            return RedirectToAction("MockPayment", new { investorId });
        }

=======
>>>>>>> 2fe88181585ef6cc33a731e087893af72b6b92a1
        public IActionResult Privacy()
        {
            return View(new Owner());
        }

       

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Sign out of the authentication scheme set up during Login
            await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

            // Pass a confirmation message to the login page
            TempData["SuccessMessage"] = "You have been successfully logged out.";

            return RedirectToAction("Login", "Home");
        }
<<<<<<< HEAD


=======
>>>>>>> 2fe88181585ef6cc33a731e087893af72b6b92a1
    }
}
