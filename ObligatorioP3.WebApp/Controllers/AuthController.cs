using Microsoft.AspNetCore.Mvc;
using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Web.Controllers
{
    public class AuthController : Controller
    {
        private ICULogin _cuLogin;

        
        public AuthController(ICULogin cuLogin)
        {
            _cuLogin = cuLogin;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(DTOLogin dto)
        {
            try
            {
                DTOUsuario usuario = _cuLogin.Login(dto);

                HttpContext.Session.SetString("LogueadoEmail", usuario.Email);
                HttpContext.Session.SetString("LogueadoRol", usuario.Rol);
                HttpContext.Session.SetString("LogueadoNombre", usuario.NombreCompleto);
                HttpContext.Session.SetInt32("LogueadoId", usuario.Id);

                return RedirectToAction("Index", "Home");
            }
            catch (DatosInvalidosException)
            {
                ViewBag.msg = "Los datos no son válidos";
            }
            catch (Exception e)
            {
                ViewBag.msg = e.Message;
            }

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}