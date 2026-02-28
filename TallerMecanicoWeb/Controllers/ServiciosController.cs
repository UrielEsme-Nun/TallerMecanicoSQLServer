using Microsoft.AspNetCore.Mvc;
using TallerMecanicoWeb.Models;
using System.Linq;

namespace TallerMecanicoWeb.Controllers
{
    public class ServiciosController : Controller
    {
        private readonly TallerMecanicoContext _context;

        public ServiciosController(TallerMecanicoContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var servicios = _context.Servicios.ToList();
            return View(servicios);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Servicio servicio)
        {
            if (ModelState.IsValid)
            {
                _context.Servicios.Add(servicio);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(servicio);
        }
    }
}
