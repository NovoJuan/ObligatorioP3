
using System;

namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public class Auditoria
    {
        public int Id { get; set; }
        public string Operacion { get; set; } // "ALTA", "BAJA", "MODIFICACION"
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }

        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; }

        public int TipoGastoId { get; set; }
        public TipoGasto TipoGasto { get; set; }

        public Auditoria() { }

        public Auditoria(string operacion, string descripcion, Usuario usuario, TipoGasto tipoGasto)
        {
            Operacion = operacion;
            Descripcion = descripcion;
            UsuarioId = usuario.Id;
            TipoGastoId = tipoGasto.Id;
            Fecha = DateTime.Now;
        }
    }
}