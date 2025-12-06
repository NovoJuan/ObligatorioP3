using System;

namespace ObligatorioP3.LogicaNegocio.Excepciones
{
    public class NombreVacioException : Exception
    {
        public NombreVacioException(string mensaje) : base(mensaje) { }
    }
}
