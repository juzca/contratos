using ContratoFront.Models;
using ContratoFront.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContratoFront.Controllers
{
    public class ContratoController : Controller
    {
        private readonly ContratoServices _services;
        public ContratoController(ContratoServices services)
        {
            _services = services;
        }
        public async Task<IActionResult> Index(string? proveedor, int? estado, DateTime? desde, DateTime? hasta)
        {
            var contratos = await _services.ObtenerContratosAsync(proveedor, estado, desde, hasta);
            return View(contratos);
        }

        public IActionResult Crear()
        {
            return View(new ContratoCreacionModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ContratoCreacionModel model, IFormFile archivo)
        {
            if (archivo == null || archivo.Length == 0)
                ModelState.AddModelError("archivo", "El archivo PDF del contrato es obligatorio.");

            if (ModelState.IsValid)
            {
                var exito = await _services.CrearContratoAsync(model, archivo!);
                if (exito) return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "Ocurrió un error al guardar en la API.");
            }
            return View(model);
        }

        public async Task<IActionResult> Descargar(int id)
        {
            var resultado = await _services.DescargarArchivoAsync(id);

            if (resultado == null)
            {
                TempData["Error"] = "El archivo no se encuentra disponible.";
                return RedirectToAction(nameof(Index));
            }

            var (bytes, contentType, fileName) = resultado.Value;
            return File(bytes!, contentType, fileName);
        }
    }
}
