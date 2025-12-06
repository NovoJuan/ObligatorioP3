using System;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public class PagoUnico : Pago
    {
        public DateTime FechaPago { get; set; }
        public string NumeroRecibo { get; set; }

        public PagoUnico() { }

        public PagoUnico(decimal monto, string metodoPago, string descripcion, DateTime fechaPago, string numeroRecibo)
        {
            if (string.IsNullOrEmpty(numeroRecibo))
                throw new DatosInvalidosException("El número de recibo es requerido");

            Monto = monto;
            MetodoPago = metodoPago;
            Descripcion = descripcion;
            FechaPago = fechaPago;
            NumeroRecibo = numeroRecibo;
        }
    
    public decimal CalcularMontoTotal()
        {
            return Monto;
        }

        public decimal CalcularSaldoPendiente()
        {
            return 0; 
        }
    } }