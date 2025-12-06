using ObligatorioP3.LogicaNegocio.CustomExceptions;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.LogicaNegocio.ValueObjects
{
    [ComplexType]
    public record NombreCompletoVO
    {
        public string Nombre { get; init; }
        public string Apellido { get; init; }

        public NombreCompletoVO() { }

        public NombreCompletoVO(string nombre, string apellido)
        {
            if (string.IsNullOrEmpty(nombre))
                throw new DatosInvalidosException("El nombre es requerido");

            if (string.IsNullOrEmpty(apellido))
                throw new DatosInvalidosException("El apellido es requerido");

            Nombre = nombre;
            Apellido = apellido;
        }
    }
}