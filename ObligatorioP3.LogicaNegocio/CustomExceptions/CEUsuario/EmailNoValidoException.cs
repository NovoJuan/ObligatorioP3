using System;

namespace ObligatorioP3.LogicaNegocio.Excepciones
{
    public class EmailNoValidoException : Exception
    {
        public EmailNoValidoException(string mensaje) : base(mensaje) { }
    }
}
