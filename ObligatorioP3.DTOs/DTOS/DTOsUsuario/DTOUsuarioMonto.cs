namespace ObligatorioP3.Aplicacion.DTOs.DTOsUsuario
{
    public class DTOUsuarioMonto
    {
        public int UsuarioId { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; } 
        public decimal TotalPagado { get; set; } 
    }
}