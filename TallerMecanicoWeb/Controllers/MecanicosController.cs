using Microsoft.AspNetCore.Mvc;
using TallerMecanicoWeb.Models;
using System.Linq;

namespace TallerMecanicoWeb.Controllers
{
    public class MecanicosController : Controller
    {
        private readonly TallerMecanicoContext _context;

        public MecanicosController(TallerMecanicoContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var mecanicos = _context.Mecanicos.ToList();
            return View(mecanicos);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Mecanico mecanico)
        {
            if (ModelState.IsValid)
            {
                _context.Mecanicos.Add(mecanico);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(mecanico);
        }
    }
}
