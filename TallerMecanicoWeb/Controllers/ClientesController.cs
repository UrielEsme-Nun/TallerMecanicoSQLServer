using Microsoft.AspNetCore.Mvc;
using TallerMecanicoWeb.Models;
using System.Linq;

namespace TallerMecanicoWeb.Controllers
{
    public class ClientesController : Controller
    {
        private readonly TallerMecanicoContext _context;

        public ClientesController(TallerMecanicoContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var clientes = _context.Clientes.ToList();
            return View(clientes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Clientes.Add(cliente);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }
    }
}
