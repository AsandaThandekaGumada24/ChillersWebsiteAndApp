using chillersWebsite.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using chillersWebsite.DAL;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace chillersWebsite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ChillerDbContext _context;

        public HomeController(ChillerDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(new Owner());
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
            var adminUser = _context.tblOwner.FirstOrDefault(u => u.Email == user.Email && u.Password == user.Password);
            var investorUser = _context.tblInvestors.FirstOrDefault(u => u.Email == user.Email && u.Password == user.Password);


            if (adminUser != null)
            {
                TempData["UserName"] = user.Email;

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, adminUser.Email),
                    new Claim(ClaimTypes.Role, adminUser.Postion)
                };

                var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);
                    
                    await HttpContext.SignInAsync(
                        IdentityConstants.ApplicationScheme,
                        new ClaimsPrincipal(claimsIdentity)
                    );

                return RedirectToAction("Index", "Home");

            }else if(investorUser != null)
            {
                TempData["UserName"] = user.Email;

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, investorUser.Email)
                };

                var claimsIdentity = new ClaimsIdentity(claims, IdentityConstants.ApplicationScheme);

                await HttpContext.SignInAsync(
                    IdentityConstants.ApplicationScheme,
                    new ClaimsPrincipal(claimsIdentity)
                );

                return RedirectToAction("Index", "Investor");
            }

            TempData["ErrorMessage"] = "invalid email or password";
            return RedirectToAction("Login");
        }

        public IActionResult Privacy()
        {
            return View(new Owner());
        }

        // View and manage the people using the platform (renting) to sell their goods
        public IActionResult ManageInvestor()
        {
            return View(new Owner());
        }

        // Manage The Application (Mobile App)
        public IActionResult ManageApp()
        {
            return View(new Owner());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
