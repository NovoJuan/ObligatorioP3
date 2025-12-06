using System;

namespace ObligatorioP3.Aplicacion.DTOs.DTOsPago
{
    public class DTODetallePago
    {
        public int Id { get; set; }
        public string TipoPago { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string Usuario { get; set; }
        public string TipoGasto { get; set; }

        public DateTime? FechaPago { get; set; }
        public string NumeroRecibo { get; set; }
        public DateTime? FechaDesde { get; set; }
        public DateTime? FechaHasta { get; set; }
        public decimal MontoTotal { get; set; }
    }
}