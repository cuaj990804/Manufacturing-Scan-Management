using CRUD_QRVALIDATE.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoBD")]
    public class HideViewController : Controller
    {
        private readonly ContextLabel _context;
        public HideViewController(ContextLabel context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            // Obtén los datos de la vista directamente
            var partNumbers = await _context.hideview.ToListAsync();
            return View(partNumbers);
        }

        // GET: HideViewController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: HideViewController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: HideViewController/Create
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

        // GET: HideViewController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: HideViewController/Edit/5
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

        // GET: HideViewController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: HideViewController/Delete/5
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
