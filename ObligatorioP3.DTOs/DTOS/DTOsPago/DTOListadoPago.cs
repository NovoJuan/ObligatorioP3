using System;

namespace ObligatorioP3.Aplicacion.DTOs.DTOsPago
{
    public class DTOListadoPago
    {
        public int Id { get; set; }
        public string TipoPago { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string UsuarioNombre { get; set; } 
        public string TipoGasto { get; set; }
        public decimal SaldoPendiente { get; set; }
    }
}