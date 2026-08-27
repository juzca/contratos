using Contrato.Models;

namespace Contrato.Repository
{
    public interface IContratoRepository
    {
        Task<IEnumerable<Contratos>> ObtenerTodosAsync(string? proveedor, EstadoContrato? estado, DateTime? desde, DateTime? hasta);
        Task<Contratos?> ObtenerPorIdAsync(int id);
        Task CrearAsync(Contratos contrato);
        Task ActualizarAsync(Contratos contrato);
        Task EliminarAsync(int id);
    }
}
