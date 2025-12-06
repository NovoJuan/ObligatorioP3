using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.LogicaNegocio.CustomExceptions;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.ValueObjects;

namespace ObligatorioP3.Aplicacion.Mappers
{
    public static class MapperUsuario
    {
        public static DTOUsuario FromUsuarioToDTOUsuario(Usuario usuario)
        {
            if (usuario == null) return null;

            return new DTOUsuario
            {
                Id = usuario.Id,
                NombreCompleto = $"{usuario.NombreCompleto.Nombre} {usuario.NombreCompleto.Apellido}",
                Email = usuario.Email.Valor,
                Rol = usuario.Rol?.Nombre,
                Equipo = usuario.Equipo?.Nombre
            };
        }

        public static Usuario FromDTOAltaUsuarioToUsuario(DTOAltaUsuario dto, Rol rol, Equipo equipo)
        {
            if (rol == null)
                throw new DatosInvalidosException("Rol no válido");

            if (equipo == null)
                throw new DatosInvalidosException("Equipo no válido");

            return new Usuario(dto.Nombre, dto.Apellido, dto.Password, rol, equipo.Id);
        }

        public static Usuario FromDTOAltaUsuarioToUsuarioConEmail(DTOAltaUsuario dto, Rol rol, Equipo equipo, string emailUnico)
        {
            // Crear usuario normal
            var usuario = new Usuario(dto.Nombre, dto.Apellido, dto.Password, rol, equipo.Id);

            // Sobrescribir el email con el único generado
            usuario.Email = new EmailVO { Valor = emailUnico };

            return usuario;
        }

    }
}