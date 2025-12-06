using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.Web.Filtros;
using ObligatorioP3.Web.Models;

namespace ObligatorioP3.Web.Controllers
{
    public class UsuarioController : Controller
    {
        private ICUAltaUsuario _cuAltaUsuario;
        private IRepositorioEquipo _repoEquipo;

        public UsuarioController(ICUAltaUsuario cuAltaUsuario, IRepositorioEquipo repoEquipo)
        {
            _cuAltaUsuario = cuAltaUsuario;
            _repoEquipo = repoEquipo;
        }

        [LogueadoAuthorize]
        public IActionResult Create()
        {
         
            var rol = HttpContext.Session.GetString("LogueadoRol");
            if (rol != "Gerente" && rol != "Administrador")
            {
                return RedirectToAction("Index", "Home");
            }

            var viewModel = new AltaUsuarioViewModel
            {
                Equipos = _repoEquipo.FindAll()
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Create(AltaUsuarioViewModel viewModel)
        {
            try
            {
                var rol = HttpContext.Session.GetString("LogueadoRol");
                if (rol == "Gerente" || rol == "Administrador")
                {
                    _cuAltaUsuario.AltaUsuario(viewModel.Usuario);
                    ViewBag.msg = "Usuario creado correctamente";
                }
            }
            catch (Exception e)
            {
                ViewBag.msg = e.Message;
            }

            // Recargar equipos
            viewModel.Equipos = _repoEquipo.FindAll();
            return View(viewModel);
        }
    }
}