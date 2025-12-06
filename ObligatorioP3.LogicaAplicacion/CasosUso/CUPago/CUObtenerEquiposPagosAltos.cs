
using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUPago
{
    public class CUObtenerEquiposPagosAltos : ICUObtenerEquiposPagosAltos
    {
        private readonly IRepositorioPago _repositorioPago;

        public CUObtenerEquiposPagosAltos(IRepositorioPago repositorioPago)
        {
            _repositorioPago = repositorioPago;
        }

        public List<DTOEquipoPagosAltos> ObtenerEquiposConPagosAltos(decimal monto)
        {
            try
            {
                var equipos = _repositorioPago.ObtenerEquiposConPagosUnicosSuperioresA(monto);
                var resultado = new List<DTOEquipoPagosAltos>();

                foreach (var equipo in equipos)
                {
                    resultado.Add(new DTOEquipoPagosAltos
                    {
                        Id = equipo.Id,
                        Nombre = equipo.Nombre,
                        MontoMayorPago = monto
                    });
                }

                return resultado;
            }
            catch (Exception e)
            {
                throw new DatosInvalidosException("Error al obtener equipos con pagos altos");
            }
        }
    }
}