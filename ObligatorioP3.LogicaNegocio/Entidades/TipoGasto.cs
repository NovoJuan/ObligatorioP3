using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public class TipoGasto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public TipoGasto() { }

        public TipoGasto(string nombre, string descripcion)
        {
            if (string.IsNullOrEmpty(nombre))
                throw new DatosInvalidosException("El nombre del tipo de gasto es requerido");

            Nombre = nombre;
            Descripcion = descripcion;
        }
    }
}