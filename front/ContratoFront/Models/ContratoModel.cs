namespace ContratoFront.Models
{
    public class ContratoModel
    {
        public int Id { get; set; }
        public string Proveedor { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public int Estado { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string? RutaArchivo { get; set; }
    }
}
