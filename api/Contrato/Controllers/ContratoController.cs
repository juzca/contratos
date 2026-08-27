using Contrato.Data;
using Contrato.Models;
using Contrato.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Contrato.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContratoController : ControllerBase
    {
        private readonly IContratoRepository _repository;
        private readonly IWebHostEnvironment _environment;
        public ContratoController(IContratoRepository repository, IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] string? proveedor, [FromQuery] EstadoContrato? estado, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var contratos = await _repository.ObtenerTodosAsync(proveedor, estado, desde, hasta);

            foreach (var item in contratos)
            {
                var diasParaVencer = (item.FechaVencimiento - DateTime.Now).Days;
                if (diasParaVencer < 0 && item.Estado != EstadoContrato.Inactivo)
                    item.Estado = EstadoContrato.Vencido;
                else if (diasParaVencer <= 30 && diasParaVencer >= 0 && item.Estado != EstadoContrato.Inactivo)
                    item.Estado = EstadoContrato.PorVencer;
            }

            return Ok(contratos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var contrato = await _repository.ObtenerPorIdAsync(id);
            if (contrato == null)
                return NotFound(new { mensaje = "Contrato no encontrado" });

            return Ok(contrato);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Crear([FromForm] Contratos contrato, IFormFile? archivo)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (archivo != null && archivo.Length > 0)
            {
                string uploadsFolder = Path.Combine(_environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string nombreUnico = Guid.NewGuid().ToString() + Path.GetExtension(archivo.FileName);
                string filePath = Path.Combine(uploadsFolder, nombreUnico);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await archivo.CopyToAsync(fileStream);
                }

                contrato.RutaArchivo = "/uploads/" + nombreUnico;
                contrato.NombreArchivoOriginal = archivo.FileName;
            }

            await _repository.CrearAsync(contrato);

            return CreatedAtAction(nameof(ObtenerPorId), new { id = contrato.Id }, contrato);
        }

        [HttpGet("{id}/archivo")]
        public async Task<IActionResult> DescargarArchivo(int id)
        {
            var contrato = await _repository.ObtenerPorIdAsync(id);
            if (contrato == null || string.IsNullOrEmpty(contrato.RutaArchivo))
                return NotFound(new { mensaje = "El contrato o su archivo no existen" });

            string basePath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string filePath = Path.Combine(basePath, contrato.RutaArchivo.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
                return NotFound(new { mensaje = "El archivo físico no fue encontrado" });

            byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/pdf", contrato.NombreArchivoOriginal ?? "contrato.pdf");
        }
    }
}
