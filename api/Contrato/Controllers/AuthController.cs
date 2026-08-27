
using Contrato.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Contrato.Models;
using Contrato.DTO;

namespace Contrato.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        public AuthController(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            var usuario = await _usuarioRepository.ValidarCredencialesAsync(model.Email, model.Password);

            if (usuario == null)
                return Unauthorized(new { mensaje = "Credenciales incorrectas" });

            var token = GenerarJwtToken(usuario);
            return Ok(new { token, nombre = usuario.Nombre, email = usuario.Email });
        }

        [HttpPost("registro")]
        public async Task<IActionResult> Registro([FromBody] Usuario usuario)
        {
            var exito = await _usuarioRepository.RegistrarAsync(usuario);
            if (!exito)
                return BadRequest(new { mensaje = "No se pudo registrar el usuario" });

            return Ok(new { mensaje = "Usuario registrado correctamente" });
        }

        private string GenerarJwtToken(Usuario usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Name, usuario.Nombre)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ClaveSecretaSuperSeguraParaJWT2026!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: "ContratoApi",
                audience: "ContratoFront",
                claims: claims,
                expires: DateTime.Now.AddHours(4),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
