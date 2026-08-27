using Contrato.Data;
using Contrato.Models;
using Microsoft.EntityFrameworkCore;

namespace Contrato.Repository
{
    public class ContratoRepository : IContratoRepository
    {
        private readonly ContratoDbContext _context;
        public ContratoRepository(ContratoDbContext context)
        {
            _context = context;
        }
        public async Task ActualizarAsync(Contratos contrato)
        {
            _context.Contratos.Update(contrato);
            await _context.SaveChangesAsync();
        }

        public async Task CrearAsync(Contratos contrato)
        {
            await _context.Contratos.AddAsync(contrato);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            var item = await _context.Contratos.FindAsync(id);
            if (item != null) { 
                _context.Contratos.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Contratos?> ObtenerPorIdAsync(int id)
        {
            return await _context.Contratos.FindAsync(id);
        }

        public async Task<IEnumerable<Contratos>> ObtenerTodosAsync(string? proveedor, EstadoContrato? estado, DateTime? desde, DateTime? hasta)
        {
            var query = _context.Contratos.AsQueryable();
            if (!string.IsNullOrWhiteSpace(proveedor))
                query = query.Where(c => c.Proveedor.Contains(proveedor));
            if(estado.HasValue)
                query = query.Where(c=> c.Estado == estado.Value);
            if(desde.HasValue)
                query = query.Where(c=>c.FechaInicio >= desde.Value);
            if(hasta.HasValue)
                query = query.Where(c=>c.FechaVencimiento <= hasta.Value);
            return await query.OrderByDescending(c => c.FechaVencimiento).ToListAsync();
        }
    }
}
