using Microsoft.AspNetCore.Mvc;
using ObligatorioP3.Web.Filtros;

namespace ObligatorioP3.Web.Controllers
{
    public class HomeController : Controller
    {
        [LogueadoAuthorize]
        public IActionResult Index()
        {
            ViewBag.UsuarioNombre = HttpContext.Session.GetString("LogueadoNombre");
            ViewBag.UsuarioRol = HttpContext.Session.GetString("LogueadoRol");
            return View();
        }
    }
}