using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ObligatorioP3.WebAPI.Controllers 
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ICULogin _cuLogin;

        public AuthController(ICULogin cuLogin)
        {
            _cuLogin = cuLogin;
        }

        [HttpPost("login")]
        public IActionResult Login(DTOLogin dto)
        {
            try
            {
               
                DTOUsuario usuario = _cuLogin.Login(dto);

                // Generar el token JWT
                var clave = "UTzl^7yPl$5xrT6&{7RZCSG&O42MEK89$CW1XXRrN(>XqIp{W4s2S5$>KT$6CG!2M]'ZlrqH-t%eI4.X9W~u#qO+oX£+[?7QDAa";
                var claveCodificada = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));

                // Crear claims con los datos del DTOUsuario
                List<Claim> claims = new()
                {
                    new Claim(ClaimTypes.Email, usuario.Email),
                    new Claim(ClaimTypes.Role, usuario.Rol),
                    new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                    new Claim("UserId", usuario.Id.ToString()), // Claim personalizado para el ID
                    new Claim("Equipo", usuario.Equipo ?? "") // Claim para el equipo
                };

                var credenciales = new SigningCredentials(claveCodificada, SecurityAlgorithms.HmacSha512Signature);

                var token = new JwtSecurityToken(
                    claims: claims,
                    expires: DateTime.Now.AddDays(1),
                    signingCredentials: credenciales
                );

                var jwt = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(new
                {
                    Id = usuario.Id,
                    NombreCompleto = usuario.NombreCompleto,
                    Email = usuario.Email,
                    Rol = usuario.Rol,
                    Equipo = usuario.Equipo,
                    Token = jwt
                });
            }
            catch (DatosInvalidosException e)
            {
                return Unauthorized(new { message = e.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Error en el proceso de login" });
            }
        }
    }
}