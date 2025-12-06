
using ObligatorioP3.Aplicacion.DTOs.DTOsPago;

namespace ObligatorioP3.Aplicacion.ICasosUso.ICUPago
{
    public interface ICUObtenerPagosUsuario
    {
        List<DTODetallePago> ObtenerPagosPorUsuario(int usuarioId);
    }
}