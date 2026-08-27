using System.ComponentModel.DataAnnotations;

namespace Contrato.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;
    }
}
