using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using ObligatorioP3.LogicaNegocio.ValueObjects;

namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public class Usuario
    {
        public int Id { get; set; }
        public NombreCompletoVO NombreCompleto { get; set; }
        public EmailVO Email { get; set; }
        public string Password { get; set; }

    
        public int RolId { get; set; }
        public int EquipoId { get; set; }

       
        public Rol Rol { get; set; }
        public Equipo Equipo { get; set; }

        public Usuario() { }

        public Usuario(string nombre, string apellido, string password, Rol rol, int equipoId)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 8)
                throw new DatosInvalidosException("La contraseña debe tener al menos 8 caracteres");

            NombreCompleto = new NombreCompletoVO(nombre, apellido);
            Email = new EmailVO(nombre, apellido);
            Password = password;

           
            RolId = rol.Id;
            EquipoId = equipoId;

            Rol = rol;
        }

        
        private string GenerarEmail(string nombre, string apellido)
        {
            string nombreParte = nombre.Length >= 3 ? nombre.Substring(0, 3).ToLower() : nombre.ToLower();
            string apellidoParte = apellido.Length >= 3 ? apellido.Substring(0, 3).ToLower() : apellido.ToLower();

            nombreParte = QuitarTildes(nombreParte);
            apellidoParte = QuitarTildes(apellidoParte);

            return $"{nombreParte}{apellidoParte}@laempresa.com";
        }

        private string QuitarTildes(string texto)
        {
            return texto
                .Replace("á", "a").Replace("é", "e").Replace("í", "i")
                .Replace("ó", "o").Replace("ú", "u")
                .Replace("ñ", "n");
        }
    }
}