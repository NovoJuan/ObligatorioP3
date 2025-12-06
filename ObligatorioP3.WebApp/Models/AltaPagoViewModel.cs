using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.DTOs.DTOsTipoGasto;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ObligatorioP3.Web.Models
{
    public class AltaPagoViewModel
    {
        // El DTO tiene los datos para el alta 
        public DTOAltaPago Pago { get; set; } = new DTOAltaPago();

        
        public List<SelectListItem> TiposPago { get; set; } = new List<SelectListItem>()
        {
            new SelectListItem{ Text = "Pago Único", Value = "Unico" },
            new SelectListItem{ Text = "Pago Recurrente", Value = "Recurrente" }
        };

        public List<SelectListItem> MetodosPago { get; set; } = new List<SelectListItem>()
        {
            new SelectListItem{ Text = "EFECTIVO", Value = "EFECTIVO" },
            new SelectListItem{ Text = "CREDITO", Value = "CREDITO" }
        };

        // Lista de tipos de gasto
        public List<DTOTipoGasto> TiposGasto { get; set; } = new List<DTOTipoGasto>();
    }
}