using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions;
using System;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUUsuario
{
    public class CUAltaUsuario : ICUAltaUsuario
    {
        private IRepositorioUsuario _repoUsuario;
        private IRepositorioEquipo _repoEquipo;
        private IRepositorioRol _repoRol;  

        public CUAltaUsuario(IRepositorioUsuario repoUsuario, IRepositorioEquipo repoEquipo, IRepositorioRol repoRol)
        {
            _repoUsuario = repoUsuario;
            _repoEquipo = repoEquipo;
            _repoRol = repoRol;  
        }

        public void AltaUsuario(DTOAltaUsuario nuevo)
        {
            try
            {
                // Buscar equipo
                Equipo equipo = _repoEquipo.FindById(nuevo.EquipoId);
                if (equipo == null)
                    throw new DatosInvalidosException("Equipo no encontrado");

                // Validar rol permitido
                if (nuevo.NombreRol != "Empleado" && nuevo.NombreRol != "Gerente")
                    throw new DatosInvalidosException("Solo se pueden crear usuarios con rol Empleado o Gerente");

               
                Rol rol = _repoRol.FindByNombre(nuevo.NombreRol);
                if (rol == null)
                    throw new DatosInvalidosException($"No existe el rol '{nuevo.NombreRol}'. Contacte al administrador.");

                // GENERAR EMAIL ÚNICO
                string emailUnico = GenerarEmailUnico(nuevo.Nombre, nuevo.Apellido);

               
                Usuario u = MapperUsuario.FromDTOAltaUsuarioToUsuarioConEmail(nuevo, rol, equipo, emailUnico);

                _repoUsuario.Add(u);
            }
            catch (DatosInvalidosException e)
            {
                throw e;
            }
        }

        private string GenerarEmailUnico(string nombre, string apellido)
        {
            // 1. Generar usuario base (sin dominio)
            string usuarioBase = GenerarUsuarioBase(nombre, apellido);

            // 2. Verificar si ya existe y generar único
            string emailFinal = $"{usuarioBase}@laempresa.com";
            var random = new Random();
            int intentos = 0;

            // Verificar si el email ya existe y generar variantes
            while (_repoUsuario.FindByEmail(emailFinal) != null && intentos < 1000)
            {
                intentos++;
                // Generar número aleatorio entre 1000 y 9999
                int numeroAleatorio = random.Next(1000, 10000);
                // Agregar el número ANTES del @ (CORRECCIÓN)
                emailFinal = $"{usuarioBase}{numeroAleatorio}@laempresa.com";
            }

            if (intentos >= 1000)
            {
                throw new DatosInvalidosException("No se pudo generar un email único después de múltiples intentos");
            }

            return emailFinal;
        }

        private string GenerarUsuarioBase(string nombre, string apellido)
        {
            // Normalizar caracteres especiales
            string nombreNormalizado = nombre.ToLower()
                .Replace("á", "a").Replace("é", "e").Replace("í", "i")
                .Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n");

            string apellidoNormalizado = apellido.ToLower()
                .Replace("á", "a").Replace("é", "e").Replace("í", "i")
                .Replace("ó", "o").Replace("ú", "u").Replace("ñ", "n");

            // Quitar caracteres no alfabéticos
            nombreNormalizado = System.Text.RegularExpressions.Regex.Replace(nombreNormalizado, @"[^a-z]", "");
            apellidoNormalizado = System.Text.RegularExpressions.Regex.Replace(apellidoNormalizado, @"[^a-z]", "");

            // Tomar primeras 3 letras (o menos si el nombre/apellido son cortos)
            string parteNombre = nombreNormalizado.Length >= 3 ? nombreNormalizado.Substring(0, 3) : nombreNormalizado;
            string parteApellido = apellidoNormalizado.Length >= 3 ? apellidoNormalizado.Substring(0, 3) : apellidoNormalizado;

            return $"{parteNombre}{parteApellido}"; // Solo retorna el usuario, sin dominio
        }
    }
}