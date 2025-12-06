using System;

namespace ObligatorioP3.LogicaNegocio.Excepciones
{
    public class PasswordNoValidaException : Exception
    {
        public PasswordNoValidaException(string mensaje) : base(mensaje) { }
    }
}
