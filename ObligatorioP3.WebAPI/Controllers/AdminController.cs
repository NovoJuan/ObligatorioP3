
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUAuditoria;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Administrador")]
    public class AdminController : ControllerBase
    {
        private readonly ICUCambiarPassword _cuCambiarPassword;
        private readonly ICUObtenerAuditoriaTipoGasto _cuObtenerAuditoriaTipoGasto;

        public AdminController(ICUCambiarPassword cuCambiarPassword,
            ICUObtenerAuditoriaTipoGasto cuObtenerAuditoriaTipoGasto)
        {
            _cuCambiarPassword = cuCambiarPassword;
            _cuObtenerAuditoriaTipoGasto = cuObtenerAuditoriaTipoGasto;
        }

        // RF3: Resetear contraseña de usuario
        [HttpPost("reset-password/{usuarioId}")]
        public IActionResult ResetPassword(int usuarioId)
        {
            try
            {
                var resultado = _cuCambiarPassword.CambiarPassword(usuarioId);
                return Ok(resultado);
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
        // RF6: Auditoría por tipo de gasto
        [HttpGet("auditoria/{tipoGastoId}")]
        public IActionResult GetAuditoria(int tipoGastoId)
        {
            try
            {
                var auditoria = _cuObtenerAuditoriaTipoGasto.ObtenerAuditoriaPorTipoGasto(tipoGastoId);
                return Ok(auditoria);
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