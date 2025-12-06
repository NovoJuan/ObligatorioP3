using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUPago
{
    public class CUObtenerDetallePago : ICUObtenerDetallePago
    {
        private IRepositorioPago _repoPago;

        public CUObtenerDetallePago(IRepositorioPago repoPago)
        {
            _repoPago = repoPago;
        }

        public DTODetallePago ObtenerDetallePago(int idPago)
        {
            if (idPago <= 0)
                throw new DatosInvalidosException("ID de pago no válido");

            var pago = _repoPago.FindById(idPago);

            if (pago == null)
                throw new DatosInvalidosException("Pago no encontrado");

            return MapperPago.FromPagoToDTODetallePago(pago);
        }
    }
}