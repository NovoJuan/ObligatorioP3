namespace ObligatorioP3.Aplicacion.DTOs.DTOsUsuario
{
    public class DTOAltaUsuario
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Password { get; set; }
        public string NombreRol { get; set; } // "Empleado" o "Gerente"
        public int EquipoId { get; set; }
    }
}