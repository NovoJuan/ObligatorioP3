
using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUPago
{
    public class CUObtenerPagosUsuario : ICUObtenerPagosUsuario
    {
        private readonly IRepositorioPago _repositorioPago;

        public CUObtenerPagosUsuario(IRepositorioPago repositorioPago)
        {
            _repositorioPago = repositorioPago;
        }

        public List<DTODetallePago> ObtenerPagosPorUsuario(int usuarioId)
        {
            try
            {
                var pagos = _repositorioPago.FindByUsuarioId(usuarioId);
                var resultado = new List<DTODetallePago>();

                foreach (var pago in pagos)
                {
                    var dtoPago = MapperPago.FromPagoToDTODetallePago(pago);
                    resultado.Add(dtoPago);
                }

                return resultado;
            }
            catch (Exception e)
            {
                throw new DatosInvalidosException("Error al obtener pagos del usuario");
            }
        }
    }
}