
using System;

namespace ObligatorioP3.Aplicacion.DTOs.DTOsAuditoria
{
    public class DTODetalleAuditoria
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public string UsuarioNombre { get; set; }
        public string TipoGastoNombre { get; set; }

        public string FechaFormateada => Fecha.ToString("dd/MM/yyyy HH:mm");
    }
}