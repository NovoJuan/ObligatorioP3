using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using System.Collections.Generic;

namespace ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario
{
    public interface ICUUsuariosSuperanMonto
    {
        List<DTOUsuarioMonto> ObtenerUsuariosSuperanMonto(decimal monto);
    }
}