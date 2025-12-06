using Microsoft.AspNetCore.Mvc;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.Web.Filtros;

namespace ObligatorioP3.Web.Controllers
{
    public class ListadoPagoController : Controller
    {
        private ICUListadoMensualPagos _cuListadoMensualPagos;

        public ListadoPagoController(ICUListadoMensualPagos cuListadoMensualPagos)
        {
            _cuListadoMensualPagos = cuListadoMensualPagos;
        }

        [LogueadoAuthorize]
        public IActionResult Index()
        {
            // Solo Gerente puede ver listado mensual
            if (HttpContext.Session.GetString("LogueadoRol") != "Gerente")
            {
                return RedirectToAction("Index", "Home");
            }

            // Por defecto mostrar mes y año actual
            var mes = DateTime.Now.Month;
            var anio = DateTime.Now.Year;

            ViewBag.Mes = mes;
            ViewBag.Anio = anio;

            try
            {
                var pagos = _cuListadoMensualPagos.ObtenerListadoMensual(mes, anio);
                return View(pagos);
            }
            catch (Exception e)
            {
                ViewBag.Error = e.Message;
                return View(new List<object>());
            }
        }

        [HttpPost]
        public IActionResult Index(int mes, int anio)
        {
            if (HttpContext.Session.GetString("LogueadoRol") != "Gerente")
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Mes = mes;
            ViewBag.Anio = anio;

            try
            {
                var pagos = _cuListadoMensualPagos.ObtenerListadoMensual(mes, anio);
                return View(pagos);
            }
            catch (Exception e)
            {
                ViewBag.Error = e.Message;
                return View(new List<object>());
            }
        }
    }
}