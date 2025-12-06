
namespace ClienteHttpObligatorio.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public string TipoPago { get; set; }
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string TipoGasto { get; set; }
        public decimal SaldoPendiente { get; set; }
    }
}