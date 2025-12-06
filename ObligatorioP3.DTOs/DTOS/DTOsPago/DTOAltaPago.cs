using System;

namespace ObligatorioP3.Aplicacion.DTOs.DTOsPago
{
    public class DTOAltaPago
    {
        public string TipoPago { get; set; } // "Unico" o "Recurrente"

        // Propiedades comunes
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Descripcion { get; set; }
        public int TipoGastoId { get; set; }
        public int UsuarioId { get; set; }

        // Propiedades específicas de PagoUnico
        public DateTime? FechaPago { get; set; }
        public string NumeroRecibo { get; set; }

        // Propiedades específicas de PagoRecurrente
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
    }
}