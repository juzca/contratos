using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Contrato.Models
{
    public class Contratos
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del proveedor es obligatorio")]
        [StringLength(150)]
        public string Proveedor { get; set; } = string.Empty;

        [Required(ErrorMessage = "El monto es obligatorio")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Monto { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaVencimiento { get; set; }

        public EstadoContrato Estado { get; set; }

        [Required]
        public string Descripcion { get; set; } = string.Empty;

        public string? RutaArchivo { get; set; }
        public string? NombreArchivoOriginal { get; set; }
    }
}
