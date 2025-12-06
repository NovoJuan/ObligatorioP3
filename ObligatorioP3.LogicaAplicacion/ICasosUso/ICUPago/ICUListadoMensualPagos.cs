using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using System.Collections.Generic;

namespace ObligatorioP3.Aplicacion.ICasosUso.ICUPago
{
    public interface ICUListadoMensualPagos
    {
        List<DTOListadoPago> ObtenerListadoMensual(int mes, int anio);
    }
}