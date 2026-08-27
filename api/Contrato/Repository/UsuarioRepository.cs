using Contrato.Data;
using Contrato.Models;
using Microsoft.EntityFrameworkCore;

namespace Contrato.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ContratoDbContext _context;

        public UsuarioRepository(ContratoDbContext context)
        {
            _context = context;
        }
        public async Task<bool> RegistrarAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<Usuario?> ValidarCredencialesAsync(string email, string password)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
        }
    }
}
