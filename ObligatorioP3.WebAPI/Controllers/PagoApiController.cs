
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using System.Security.Claims;

namespace ObligatorioP3.Web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagoApiController : ControllerBase
    {
        private ICUObtenerDetallePago _cuObtenerDetallePago;
        private ICUObtenerPagosUsuario _cuObtenerPagosUsuario;
        private ICUAltaPago _cuAltaPago;
        private ICUObtenerEquiposPagosAltos _cuObtenerEquiposPagosAltos;


        public PagoApiController(
            ICUObtenerDetallePago cuObtenerDetallePago,
            ICUObtenerPagosUsuario cuObtenerPagosUsuario,
            ICUAltaPago cuAltaPago,
            ICUObtenerEquiposPagosAltos cuObtenerEquiposPagosAltos)
        {
            _cuObtenerDetallePago = cuObtenerDetallePago;
            _cuObtenerPagosUsuario = cuObtenerPagosUsuario;
            _cuAltaPago = cuAltaPago;
            _cuObtenerEquiposPagosAltos = cuObtenerEquiposPagosAltos;
        }

        // RF7 del Obligatorio 1 (ya lo tienes)
        [HttpGet("{id}")]
        public IActionResult GetPago(int id)
        {
            try
            {
                DTODetallePago pago = _cuObtenerDetallePago.ObtenerDetallePago(id);
                return Ok(pago);
            }
            catch (DatosInvalidosException e)
            {
                return NotFound();
            }
            catch (Exception e)
            {
                return StatusCode(500);
            }
        }

        // RF2 del Obligatorio 2: Obtener pagos del usuario logueado
        [HttpGet("mispagos")]
        [Authorize]
        public IActionResult GetMisPagos()
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst("UserId").Value);
                List<DTODetallePago> pagos = _cuObtenerPagosUsuario.ObtenerPagosPorUsuario(usuarioId);
                return Ok(pagos);
            }
            catch (DatosInvalidosException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception e)
            {
                return StatusCode(500);
            }
        }

        // RF5 del Obligatorio 2: Alta de pago
        [HttpPost]
        [Authorize]
        public IActionResult AltaPago(DTOAltaPago dto)
        {
            try
            {
                var usuarioId = int.Parse(User.FindFirst("UserId").Value);
                dto.UsuarioId = usuarioId;

                _cuAltaPago.AltaPago(dto);
                return StatusCode(204);
            }
            catch (DatosInvalidosException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception e)
            {
                return StatusCode(500);
            }
        }

        // RF4: Equipos con pagos únicos > monto (solo Gerentes)
        [HttpGet("equipos-con-pagos-altos")]
        [Authorize(Roles = "Gerente")]
        public IActionResult GetEquiposConPagosAltos([FromQuery] decimal monto)
        {
            try
            {
                List<DTOEquipoPagosAltos> equipos = _cuObtenerEquiposPagosAltos.ObtenerEquiposConPagosAltos(monto);
                return Ok(equipos);
            }
            catch (DatosInvalidosException e)
            {
                return BadRequest(e.Message);
            }
            catch (Exception e)
            {
                return StatusCode(500);
            }
        }
    }
}