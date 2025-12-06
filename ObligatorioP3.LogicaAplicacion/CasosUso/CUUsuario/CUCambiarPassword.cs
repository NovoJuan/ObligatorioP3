
using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUUsuario
{
    public class CUCambiarPassword : ICUCambiarPassword
    {
        private readonly IRepositorioUsuario _repositorioUsuario;

        public CUCambiarPassword(IRepositorioUsuario repositorioUsuario)
        {
            _repositorioUsuario = repositorioUsuario;
        }

        public DTOResetPassword CambiarPassword(int usuarioId)
        {
            try
            {
                var usuario = _repositorioUsuario.FindById(usuarioId);

                if (usuario == null)
                    throw new DatosInvalidosException("Usuario no encontrado");

                // Generar nueva contraseña aleatoria
                var nuevaPassword = GenerarPasswordAleatoria();

                // Actualizar la contraseña del usuario
                usuario.Password = nuevaPassword; 
                _repositorioUsuario.Update(usuario);

                return new DTOResetPassword { NuevaPassword = nuevaPassword };
            }
            catch (Exception e)
            {
                throw new DatosInvalidosException("Error al resetear la contraseña");
            }
        }

        private string GenerarPasswordAleatoria()
        {
            const string mayusculas = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string minusculas = "abcdefghijklmnopqrstuvwxyz";
            const string numeros = "0123456789";
            const string especiales = "!@#$%";

            var random = new Random();
            var password = new char[10];

            // Asegurar al menos un carácter de cada tipo
            password[0] = mayusculas[random.Next(mayusculas.Length)];
            password[1] = minusculas[random.Next(minusculas.Length)];
            password[2] = numeros[random.Next(numeros.Length)];
            password[3] = especiales[random.Next(especiales.Length)];

            // Completar el resto de caracteres
            const string todosCaracteres = mayusculas + minusculas + numeros + especiales;
            for (int i = 4; i < 10; i++)
            {
                password[i] = todosCaracteres[random.Next(todosCaracteres.Length)];
            }

            // Mezclar los caracteres
            return new string(password.OrderBy(x => random.Next()).ToArray());
        }
    }
}