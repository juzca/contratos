namespace ContratoFront.Models
{
    public class ContratoCreacionModel
    {
        public string Proveedor { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime FechaInicio { get; set; } = DateTime.Today;
        public DateTime FechaVencimiento { get; set; } = DateTime.Today.AddDays(30);
        public int Estado { get; set; } = 1;
        public string Descripcion { get; set; } = string.Empty;
    }
}
