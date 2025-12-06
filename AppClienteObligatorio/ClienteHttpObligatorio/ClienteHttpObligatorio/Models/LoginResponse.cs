
namespace ClienteHttpObligatorio.Models
{
    public class LoginResponse
    {
        public int Id { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string Rol { get; set; }
        public string Equipo { get; set; }
        public string Token { get; set; }
    }
}