using Microsoft.AspNetCore.Mvc;
using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto;
using ObligatorioP3.Web.Filtros;
using ObligatorioP3.Web.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ObligatorioP3.Web.Controllers
{
    public class PagoController : Controller
    {
        private ICUAltaPago _cuAltaPago;
        private ICUObtenerTiposGasto _cuObtenerTiposGasto;

        public PagoController(ICUAltaPago cuAltaPago,
                            ICUObtenerTiposGasto cuObtenerTiposGasto)
        {
            _cuAltaPago = cuAltaPago;
            _cuObtenerTiposGasto = cuObtenerTiposGasto;
        }

        [LogueadoAuthorize]
        public IActionResult Create()
        {
            var viewModel = new AltaPagoViewModel
            {
                TiposGasto = _cuObtenerTiposGasto.ObtenerTiposGasto()
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Create(AltaPagoViewModel viewModel)
        {
            try
            {
                // Obtener ID del usuario logueado
                var usuarioId = HttpContext.Session.GetInt32("LogueadoId");
                if (usuarioId.HasValue)
                {
                    viewModel.Pago.UsuarioId = usuarioId.Value;
                    _cuAltaPago.AltaPago(viewModel.Pago);
                    ViewBag.msg = "Pago registrado correctamente";
                }
            }
            catch (Exception e)
            {
                ViewBag.msg = e.Message;
            }

           
            viewModel.TiposGasto = _cuObtenerTiposGasto.ObtenerTiposGasto();
            return View(viewModel);
        }
    }
}