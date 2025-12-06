using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ObligatorioP3.Aplicacion.Mappers
{
    public static class MapperPago
    {
        public static Pago FromDTOAltaPagoToPago(DTOAltaPago dto, TipoGasto tipoGasto, Usuario usuario)
        {
            if (tipoGasto == null)
                throw new DatosInvalidosException("Tipo de gasto no válido");

            if (usuario == null)
                throw new DatosInvalidosException("Usuario no válido");

            if (dto.TipoPago.Equals("Unico"))
            {
                if (!dto.FechaPago.HasValue || string.IsNullOrEmpty(dto.NumeroRecibo))
                    throw new DatosInvalidosException("Fecha de pago y número de recibo son requeridos para pago único");

                return new PagoUnico(dto.Monto, dto.MetodoPago, dto.Descripcion, dto.FechaPago.Value, dto.NumeroRecibo)
                {
                    TipoGasto = tipoGasto,
                    Usuario = usuario
                };
            }
            else if (dto.TipoPago.Equals("Recurrente"))
            {
                if (!dto.FechaDesde.HasValue || !dto.FechaHasta.HasValue)
                    throw new DatosInvalidosException("Fecha desde y fecha hasta son requeridas para pago recurrente");

                return new PagoRecurrente(dto.Monto, dto.MetodoPago, dto.Descripcion, dto.FechaDesde.Value, dto.FechaHasta.Value)
                {
                    TipoGasto = tipoGasto,
                    Usuario = usuario
                };
            }
            else
            {
                throw new DatosInvalidosException("Tipo de pago no válido");
            }
        }

        public static DTODetallePago FromPagoToDTODetallePago(Pago pago)
        {
            if (pago == null) return null;

            var dto = new DTODetallePago
            {
                Id = pago.Id,
                TipoPago = pago is PagoUnico ? "Único" : "Recurrente",
                Monto = pago.Monto,
                MetodoPago = pago.MetodoPago,
                Descripcion = pago.Descripcion,
                FechaCreacion = pago.FechaCreacion,
                Usuario = $"{pago.Usuario.NombreCompleto.Nombre} {pago.Usuario.NombreCompleto.Apellido}",
                TipoGasto = pago.TipoGasto?.Nombre,
                MontoTotal = pago is PagoUnico ? pago.Monto :
                            ((PagoRecurrente)pago).Monto * CalcularMesesRecurrentes((PagoRecurrente)pago)
            };

            // Campos específicos
            if (pago is PagoUnico unico)
            {
                dto.FechaPago = unico.FechaPago;
                dto.NumeroRecibo = unico.NumeroRecibo;
            }
            else if (pago is PagoRecurrente recurrente)
            {
                dto.FechaDesde = recurrente.FechaDesde;
                dto.FechaHasta = recurrente.FechaHasta;
            }

            return dto;
        }

        private static int CalcularMesesRecurrentes(PagoRecurrente recurrente)
        {
            return ((recurrente.FechaHasta.Year - recurrente.FechaDesde.Year) * 12) +
                   (recurrente.FechaHasta.Month - recurrente.FechaDesde.Month) + 1;
        }

        public static DTOListadoPago FromPagoToDTOListadoPago(Pago pago)
        {
            if (pago == null) return null;

            var dto = new DTOListadoPago
            {
                Id = pago.Id,
                TipoPago = pago is PagoUnico ? "Único" : "Recurrente",
                Monto = pago.Monto,
                MetodoPago = pago.MetodoPago,
                Descripcion = pago.Descripcion,
                FechaCreacion = pago.FechaCreacion,
                UsuarioNombre = $"{pago.Usuario.NombreCompleto.Nombre} {pago.Usuario.NombreCompleto.Apellido}", 
                TipoGasto = pago.TipoGasto?.Nombre,
                SaldoPendiente = CalcularSaldoPendiente(pago)
            };

            return dto;
        }

        private static decimal CalcularSaldoPendiente(Pago pago)
        {
            if (pago is PagoUnico)
            {
                return 0; // Pagos únicos no tienen saldo pendiente
            }
            else if (pago is PagoRecurrente recurrente)
            {
                // Calcular meses restantes * monto mensual
                int mesesRestantes = (recurrente.FechaHasta.Year - DateTime.Now.Year) * 12 +
                                   (recurrente.FechaHasta.Month - DateTime.Now.Month);
                mesesRestantes = Math.Max(0, mesesRestantes); // No negativo

                return mesesRestantes * recurrente.Monto;
            }

            return 0;
        }

        public static List<DTOListadoPago> ToListDTOListadoPago(List<Pago> pagos)
        {
            return pagos.Select(p => FromPagoToDTOListadoPago(p)).ToList();
        }
    }
}