using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public class Equipo
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        public Equipo() { }

        public Equipo(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                throw new DatosInvalidosException("El nombre del equipo es requerido");

            Nombre = nombre;
        }
    }
}