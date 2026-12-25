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
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher<Owner> _passwordHasher;


        public HomeController(ChillerDbContext context, IPasswordHasher<Owner> passwordHasher, IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;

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
        public async Task<IActionResult> Profile(Owner updatedUser)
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

                if (!string.IsNullOrWhiteSpace(updatedUser.Password))
                {
                    currentUser.Password = _passwordHasher.HashPassword(currentUser, updatedUser.Password);
                    currentUser.IsFirstLogin = false;
                }

                await _context.SaveChangesAsync();

                // Refresh the cookie so the navbar immediately drops the "Update Password" button
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, currentUser.Email),
            new Claim(ClaimTypes.Role, currentUser.Postion ?? "Staff"),
            new Claim("IsFirstLogin", currentUser.IsFirstLogin.ToString())
        };

                var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);
                await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, new ClaimsPrincipal(claimsIdentity));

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
            if (User.IsInRole("Super Admin"))
            {
                ViewBag.TotalInvestors = _context.tblInvestors.Count();
                ViewBag.TotalStores = _context.tblStore.Count();
                ViewBag.TotalUsers = _context.tblChillers.Count();

                // Placeholder until you add an IsActive column to tblChillers
                ViewBag.ActiveUsers = ViewBag.TotalUsers;

                ViewBag.TotalStreams = 0; // Placeholder until YouTube/app integration

                // Sums all orders for now (no OrderDate filter)
                decimal totalOrdersAmount = _context.tblOrders
                    .Sum(o => (decimal?)o.TotalAmount) ?? 0m;

                ViewBag.MonthlyTotal = totalOrdersAmount.ToString("N2");
            }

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
            // 1. Check Staff / Admin (tblOwner)
            var adminUser = _context.tblOwner.FirstOrDefault(u => u.Email == user.Email);

            if (adminUser != null)
            {
                bool isPasswordValid = false;

                try
                {
                    var passwordResult = _passwordHasher.VerifyHashedPassword(adminUser, adminUser.Password, user.Password);
                    if (passwordResult == PasswordVerificationResult.Success || passwordResult == PasswordVerificationResult.SuccessRehashNeeded)
                    {
                        isPasswordValid = true;
                    }
                }
                catch
                {
                    isPasswordValid = false;
                }

                if (!isPasswordValid && adminUser.Password == user.Password)
                {
                    isPasswordValid = true;
                    adminUser.Password = _passwordHasher.HashPassword(adminUser, user.Password);
                    _context.SaveChanges();
                }

                if (isPasswordValid)
                {
                    var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, adminUser.Email),
                new Claim(ClaimTypes.Role, adminUser.Postion ?? "Staff"),
                new Claim("IsFirstLogin", adminUser.IsFirstLogin.ToString())
            };

                    var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);
                    await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, new ClaimsPrincipal(claimsIdentity));

                    if (adminUser.IsFirstLogin)
                    {
                        TempData["WarningMessage"] = "Please update your initial temporary password before continuing.";
                        return RedirectToAction("Edit", "Owner", new { id = adminUser.OwnerNum });
                    }

                    return RedirectToAction("Index", "Home");
                }
            }

            // 2. Check Investor (tblInvestors)
            var investor = _context.tblInvestors.FirstOrDefault(i => i.Email == user.Email);

            if (investor != null && investor.Password == user.Password)
            {
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, investor.Email),
            new Claim(ClaimTypes.Role, "Investor"),
            new Claim("InvestNum", investor.InvestNum.ToString())
        };

                var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);
                await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }

            TempData["ErrorMessage"] = "Invalid email or password";
            return RedirectToAction("Login");
        }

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
    }
}
