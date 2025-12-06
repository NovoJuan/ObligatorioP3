using System.Collections.Generic;
using ObligatorioP3.LogicaNegocio.CustomExceptions;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public class Rol
    {
        public int Id { get; set; }
        public string Nombre { get; set; } 
        public List<Usuario> Usuarios { get; set; }

        public Rol() { }

        public Rol(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
                throw new DatosInvalidosException("El nombre del rol es requerido");

            Nombre = nombre;
        }
    }
}