using CRUD_QRVALIDATE.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUD_QRVALIDATE.Controllers
{
    [Authorize(Policy = "PermisoBD")]
    public class JulianViewController : Controller
    {

        private readonly ContextLabel _context;
        public JulianViewController(ContextLabel context)
        {
            _context = context;
        }
        // GET: JulianViewController
        public async Task<IActionResult> Index()
        {
            // Obtén los datos de la vista directamente
            var partNumbers = await _context.julianview.ToListAsync();
            return View(partNumbers);
        }


        // GET: JulianViewController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: JulianViewController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: JulianViewController/Create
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

        // GET: JulianViewController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: JulianViewController/Edit/5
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

        // GET: JulianViewController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: JulianViewController/Delete/5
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
