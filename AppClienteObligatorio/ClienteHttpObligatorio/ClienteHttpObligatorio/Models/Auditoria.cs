namespace ClienteHttpObligatorio.Models
{
    public class Auditoria
    {
        public int Id { get; set; }
        public string Operacion { get; set; }
        public DateTime Fecha { get; set; }
        public string Descripcion { get; set; }
        public string UsuarioNombre { get; set; }
        public string TipoGastoNombre { get; set; }
    }
}