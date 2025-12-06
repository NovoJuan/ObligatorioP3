using ObligatorioP3.Aplicacion.DTOs.DTOsPago;

namespace ObligatorioP3.Aplicacion.ICasosUso.ICUPago
{
    public interface ICUObtenerDetallePago
    {
        DTODetallePago ObtenerDetallePago(int idPago);
    }
}