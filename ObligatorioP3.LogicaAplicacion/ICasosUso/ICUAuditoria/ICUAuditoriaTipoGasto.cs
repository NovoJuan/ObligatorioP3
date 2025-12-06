
using ObligatorioP3.Aplicacion.DTOs.DTOsAuditoria;
using System.Collections.Generic;

namespace ObligatorioP3.Aplicacion.ICasosUso.ICUAuditoria
{
    public interface ICUObtenerAuditoriaTipoGasto
    {
        List<DTODetalleAuditoria> ObtenerAuditoriaPorTipoGasto(int tipoGastoId);
    }
}