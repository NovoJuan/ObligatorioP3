using System;

namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public abstract class Pago
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        
        public int TipoGastoId { get; set; }
        public TipoGasto TipoGasto { get; set; }
        
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public Pago()
        {
            FechaCreacion = DateTime.Now;
        }
    }
}