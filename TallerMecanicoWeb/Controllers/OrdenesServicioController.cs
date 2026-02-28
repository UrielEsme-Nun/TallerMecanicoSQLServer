using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; // 👉 Importante
using TallerMecanicoWeb.Models;
using System.Linq;
using System.Threading.Tasks;

namespace TallerMecanicoWeb.Controllers
{
    public class OrdenesServicioController : Controller
    {
        private readonly TallerMecanicoContext _context;
        private readonly ILogger<OrdenesServicioController> _logger; // 👉 Logger

        public OrdenesServicioController(TallerMecanicoContext context, ILogger<OrdenesServicioController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            var ordenes = _context.OrdenesServicio
                .Include(o => o.Vehiculo)
                .ToList();

            return View(ordenes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrdenServicio orden)
        {
            if (ModelState.IsValid)
            {
                // 1. Log del NumeroSerie recibido
                _logger.LogInformation("NumeroSerie recibido: {NumeroSerie}", orden.NumeroSerie);

                // 2. Buscar el vehículo
                var vehiculo = _context.Vehiculos
                    .FirstOrDefault(v => v.NumeroSerie == orden.NumeroSerie);

                _logger.LogInformation("Vehículo encontrado: {Vehiculo}", vehiculo != null);

                if (vehiculo == null)
                {
                    ModelState.AddModelError("NumeroSerie", "El vehículo no existe en la base de datos.");
                    ViewBag.Vehiculos = _context.Vehiculos.ToList();
                    return View(orden);
                }

                orden.Vehiculo = vehiculo;

                // 3. Intentar guardar
                try
                {
                    _context.OrdenesServicio.Add(orden);
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Orden guardada correctamente.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al guardar la orden.");
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Vehiculos = _context.Vehiculos.ToList();
            return View(orden);
        }
    }
}
