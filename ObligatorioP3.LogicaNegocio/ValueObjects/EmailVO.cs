using ObligatorioP3.LogicaNegocio.CustomExceptions;
using System;
using System.Text;
using System.Text.RegularExpressions;
using System.ComponentModel.DataAnnotations.Schema;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
namespace ObligatorioP3.LogicaNegocio.ValueObjects
{
    [ComplexType]
    public record EmailVO
    {
        public string Valor { get; init; }

        public EmailVO() { }

        public EmailVO(string nombre, string apellido)
        {
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido))
                throw new DatosInvalidosException("Nombre y apellido son requeridos");

            Valor = GenerarEmail(nombre, apellido);
        }

        private string GenerarEmail(string nombre, string apellido)
        {
           
            string nombreNormalizado = NormalizarTexto(nombre.ToLower());
            string apellidoNormalizado = NormalizarTexto(apellido.ToLower());

           
            string parteNombre = nombreNormalizado.Length >= 3 ? nombreNormalizado.Substring(0, 3) : nombreNormalizado;
            string parteApellido = apellidoNormalizado.Length >= 3 ? apellidoNormalizado.Substring(0, 3) : apellidoNormalizado;

           
            string emailBase = $"{parteNombre}{parteApellido}@laempresa.com";

            return emailBase;
        }

        private string NormalizarTexto(string texto)
        {
           
            texto = texto.Replace("á", "a")
                        .Replace("é", "e")
                        .Replace("í", "i")
                        .Replace("ó", "o")
                        .Replace("ú", "u")
                        .Replace("ñ", "n")
                        .Replace("ü", "u");

            
            return Regex.Replace(texto, @"[^a-z]", "");
        }
    }
}