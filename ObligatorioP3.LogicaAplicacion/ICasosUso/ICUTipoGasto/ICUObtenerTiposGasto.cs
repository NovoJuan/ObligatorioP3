using ObligatorioP3.Aplicacion.DTOs.DTOsTipoGasto;
using System.Collections.Generic;

namespace ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto
{
    public interface ICUObtenerTiposGasto
    {
        List<DTOTipoGasto> ObtenerTiposGasto();
    }
}