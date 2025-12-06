using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;

namespace ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario
{
    public interface ICULogin
    {
        DTOUsuario Login(DTOLogin loginDto);
    }
}