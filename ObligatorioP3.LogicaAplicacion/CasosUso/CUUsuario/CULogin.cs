using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUUsuario
{
    public class CULogin : ICULogin
    {
        private IRepositorioUsuario _repoUsuario;

        public CULogin(IRepositorioUsuario repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }

        public DTOUsuario Login(DTOLogin loginDto)
        {
            if (string.IsNullOrEmpty(loginDto.Email) || string.IsNullOrEmpty(loginDto.Password))
                throw new DatosInvalidosException("Email y password son requeridos");

            // Buscar usuario por email
            var usuario = _repoUsuario.FindByEmail(loginDto.Email);

            if (usuario == null)
                throw new DatosInvalidosException("Credenciales inválidas");

            // Verificar password 
            if (usuario.Password != loginDto.Password)
                throw new DatosInvalidosException("Credenciales inválidas");

            // Mapear a DTO y retornar
            return MapperUsuario.FromUsuarioToDTOUsuario(usuario);
        }
    }
}