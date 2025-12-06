
using Microsoft.AspNetCore.Mvc;

namespace ClienteHttpObligatorio.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            string token = HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.NombreCompleto = HttpContext.Session.GetString("NombreCompleto");
            ViewBag.Rol = HttpContext.Session.GetString("Rol");
            ViewBag.Equipo = HttpContext.Session.GetString("Equipo");

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}