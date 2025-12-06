using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using System.Collections.Generic;

namespace ObligatorioP3.Aplicacion.CasosUso.CUPago
{
    public class CUListadoMensualPagos : ICUListadoMensualPagos
    {
        private IRepositorioPago _repoPago;

        public CUListadoMensualPagos(IRepositorioPago repoPago)
        {
            _repoPago = repoPago;
        }

        public List<DTOListadoPago> ObtenerListadoMensual(int mes, int anio)
        {
            if (mes < 1 || mes > 12)
                throw new DatosInvalidosException("Mes debe estar entre 1 y 12");

            if (anio < 2000 || anio > 2100)
                throw new DatosInvalidosException("Año no válido");

            var pagos = _repoPago.FindByMesAnio(mes, anio);

            if (pagos == null || pagos.Count == 0)
                return new List<DTOListadoPago>();

            return MapperPago.ToListDTOListadoPago(pagos);
        }
    }
}