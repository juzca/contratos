using Contrato.Models;

namespace Contrato.Repository
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ValidarCredencialesAsync(string email, string password);
        Task<bool> RegistrarAsync(Usuario usuario);
    }
}
