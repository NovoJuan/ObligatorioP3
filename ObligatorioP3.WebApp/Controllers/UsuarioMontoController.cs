using Microsoft.AspNetCore.Mvc;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.Web.Filtros;

namespace ObligatorioP3.Web.Controllers
{
    public class UsuarioMontoController : Controller
    {
        private ICUUsuariosSuperanMonto _cuUsuariosSuperanMonto;

        public UsuarioMontoController(ICUUsuariosSuperanMonto cuUsuariosSuperanMonto)
        {
            _cuUsuariosSuperanMonto = cuUsuariosSuperanMonto;
        }

        [LogueadoAuthorize]
        public IActionResult Index()
        {
          
            if (HttpContext.Session.GetString("LogueadoRol") != "Gerente")
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Index(decimal monto)
        {
            if (HttpContext.Session.GetString("LogueadoRol") != "Gerente")
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Monto = monto;

            try
            {
                var usuarios = _cuUsuariosSuperanMonto.ObtenerUsuariosSuperanMonto(monto);
                return View(usuarios);
            }
            catch (Exception e)
            {
                ViewBag.Error = e.Message;
                return View(new List<object>());
            }
        }
    }
}