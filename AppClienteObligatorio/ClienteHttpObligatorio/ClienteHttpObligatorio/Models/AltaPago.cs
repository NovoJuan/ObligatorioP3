
namespace ClienteHttpObligatorio.Models
{
    public class AltaPago
    {
        public string TipoPago { get; set; } // "Unico" o "Recurrente"
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; } // "CREDITO" o "EFECTIVO"
        public string Descripcion { get; set; }
        public int TipoGastoId { get; set; }

        // Campos específicos para PagoUnico
        public DateTime? FechaPago { get; set; }
        public string? NumeroRecibo { get; set; }

        // Campos específicos para PagoRecurrente
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }
}