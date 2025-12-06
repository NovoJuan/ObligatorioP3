using System;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.LogicaNegocio.Entidades
{
    public class PagoRecurrente : Pago
    {
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }

        public PagoRecurrente() { }

        public PagoRecurrente(decimal monto, string metodoPago, string descripcion, DateTime fechaDesde, DateTime fechaHasta)
        {
            if (fechaHasta <= fechaDesde)
                throw new DatosInvalidosException("La fecha hasta debe ser mayor a la fecha desde");

            Monto = monto;
            MetodoPago = metodoPago;
            Descripcion = descripcion;
            FechaDesde = fechaDesde;
            FechaHasta = fechaHasta;
        }
    
    public decimal CalcularMontoTotal()
        {
            int cantidadMeses = ((FechaHasta.Year - FechaDesde.Year) * 12) +
                                (FechaHasta.Month - FechaDesde.Month) + 1;
            return Monto * cantidadMeses;
        }

        public decimal CalcularSaldoPendiente(DateTime fechaActual)
        {
            if (fechaActual >= FechaHasta)
                return 0;

            int mesesRestantes = ((FechaHasta.Year - fechaActual.Year) * 12) +
                                 (FechaHasta.Month - fechaActual.Month) + 1;

            return Monto * Math.Max(0, mesesRestantes);
        }
    } }