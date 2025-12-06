using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.LogicaNegocio.Entidades;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace ObligatorioP3.Web.Models
{
    public class AltaUsuarioViewModel
    {
        // El DTO tiene los datos para el alta 
        public DTOAltaUsuario Usuario { get; set; } = new DTOAltaUsuario();

    
        public List<SelectListItem> Roles { get; set; } = new List<SelectListItem>()
        {
            new SelectListItem{ Text = "Empleado", Value = "Empleado" },
            new SelectListItem{ Text = "Gerente", Value = "Gerente" }
        };

        // Lista de equipos 
        public List<Equipo> Equipos { get; set; } = new List<Equipo>();
    }
}