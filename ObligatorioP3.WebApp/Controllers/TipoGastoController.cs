using Microsoft.AspNetCore.Mvc;
using ObligatorioP3.Aplicacion.DTOs.DTOsTipoGasto;
using ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto;
using ObligatorioP3.Web.Filtros;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Web.Controllers
{
    public class TipoGastoController : Controller
    {
        private ICUAltaTipoGasto _cuAltaTipoGasto;
        private ICUObtenerTiposGasto _cuObtenerTiposGasto;
        private IRepositorioTipoGasto _repoTipoGasto;

        public TipoGastoController(ICUAltaTipoGasto cuAltaTipoGasto,
                                 ICUObtenerTiposGasto cuObtenerTiposGasto,
                                 IRepositorioTipoGasto repoTipoGasto)
        {
            _cuAltaTipoGasto = cuAltaTipoGasto;
            _cuObtenerTiposGasto = cuObtenerTiposGasto;
            _repoTipoGasto = repoTipoGasto;
        }

        [LogueadoAuthorize]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("LogueadoRol") != "Administrador")
            {
                return RedirectToAction("Index", "Home");
            }
            return View(_cuObtenerTiposGasto.ObtenerTiposGasto());
        }

        [LogueadoAuthorize]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("LogueadoRol") != "Administrador")
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Create(DTOAltaTipoGasto nuevo)
        {
            try
            {
                if (HttpContext.Session.GetString("LogueadoRol") == "Administrador")
                {
                    _cuAltaTipoGasto.AltaTipoGasto(nuevo);
                    TempData["Success"] = "Tipo de gasto creado correctamente";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ViewBag.msg = e.Message;
            }
            return View();
        }

        [LogueadoAuthorize]
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("LogueadoRol") != "Administrador")
            {
                return RedirectToAction("Index", "Home");
            }

            var tipoGasto = _repoTipoGasto.FindById(id);
            if (tipoGasto == null)
            {
                TempData["Error"] = "Tipo de gasto no encontrado";
                return RedirectToAction("Index");
            }

            var dto = new DTOAltaTipoGasto
            {
                Nombre = tipoGasto.Nombre,
                Descripcion = tipoGasto.Descripcion
            };

            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(int id, DTOAltaTipoGasto editado)
        {
            try
            {
                if (HttpContext.Session.GetString("LogueadoRol") == "Administrador")
                {
                    var tipoGasto = _repoTipoGasto.FindById(id);
                    if (tipoGasto == null)
                    {
                        TempData["Error"] = "Tipo de gasto no encontrado";
                        return RedirectToAction("Index");
                    }

                    tipoGasto.Nombre = editado.Nombre;
                    tipoGasto.Descripcion = editado.Descripcion;

                    _repoTipoGasto.Update(tipoGasto);
                    TempData["Success"] = "Tipo de gasto actualizado correctamente";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception e)
            {
                ViewBag.msg = e.Message;
            }
            return View(editado);
        }

        [LogueadoAuthorize]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("LogueadoRol") != "Administrador")
            {
                return RedirectToAction("Index", "Home");
            }

            var tipoGasto = _repoTipoGasto.FindById(id);
            if (tipoGasto == null)
            {
                TempData["Error"] = "Tipo de gasto no encontrado";
                return RedirectToAction("Index");
            }

            try
            {
                _repoTipoGasto.Remove(id);
                TempData["Success"] = "Tipo de gasto eliminado correctamente";
            }
            catch (DatosInvalidosException e)
            {
                TempData["Error"] = e.Message;
            }
            catch (Exception e)
            {
                TempData["Error"] = "No se puede eliminar el tipo de gasto porque está en uso";
            }

            return RedirectToAction("Index");
        }
    }
}