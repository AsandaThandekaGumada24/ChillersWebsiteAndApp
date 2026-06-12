using chillersWebsite.DAL;
using chillersWebsite.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;

namespace chillersWebsite.Controllers
{
    public class InvestorController : Controller
    {
        private readonly ChillerDbContext _context;

        public InvestorController(ChillerDbContext context)
        {
            _context = context;
        }

        // GET: InvestorController
        public ActionResult Index()
        {
            return View(new Investor());
        }

        // GET: InvestorController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: InvestorController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: InvestorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InvestorController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: InvestorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: InvestorController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: InvestorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
