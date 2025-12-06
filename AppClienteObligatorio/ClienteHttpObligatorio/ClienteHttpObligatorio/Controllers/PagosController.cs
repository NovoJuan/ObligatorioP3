
using ClienteHttpObligatorio.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ClienteHttpObligatorio.Controllers
{
    public class PagosController : Controller
    {
        private readonly HttpClient _httpClient;

        public PagosController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = new Uri("https://localhost:7061/api/");
        }

        // RF2: Mis Pagos
        public async Task<IActionResult> MisPagos()
        {
            string token = HttpContext.Session.GetString("Token");
            string rol = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            // Validar rol manualmente - Solo Empleados y Gerentes
            if (rol != "Empleado" && rol != "Gerente")
            {
                ViewBag.msg = "No tienes permisos para acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.GetAsync("pagoapi/mispagos");


            if (response.IsSuccessStatusCode)
            {
                string resultado = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var pagos = JsonSerializer.Deserialize<List<Pago>>(resultado, options);
                return View(pagos);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.msg = "Error al obtener los pagos";
                return View(new List<Pago>());
            }
        }

        // RF5: Alta de Pago - GET
        public IActionResult AltaPago()
        {
            return View();
        }

        // RF5: Alta de Pago - POST
        [HttpPost]
        public async Task<IActionResult> AltaPago(AltaPago nuevoPago)
        {
            string token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var json = JsonSerializer.Serialize(nuevoPago);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("pagoapi", content);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.msg = "Pago creado correctamente";
                return RedirectToAction("MisPagos");
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                string resultado = await response.Content.ReadAsStringAsync();
                ViewBag.msg = resultado;
                return View();
            }
        }

        // RF4: Equipos con pagos altos - GET
        public IActionResult EquiposPagosAltos()
        {
            string token = HttpContext.Session.GetString("Token");
            string rol = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            // Validar rol manualmente - Solo Gerentes
            if (rol != "Gerente")
            {
                ViewBag.msg = "Solo los Gerentes pueden acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EquiposPagosAltos(decimal monto)
        {
            string token = HttpContext.Session.GetString("Token");
            string rol = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            // Validar rol manualmente - Solo Gerentes
            if (rol != "Gerente")
            {
                ViewBag.msg = "Solo los Gerentes pueden acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.GetAsync($"pagoapi/equipos-con-pagos-altos?monto={monto}");

            if (response.IsSuccessStatusCode)
            {
                string resultado = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var equipos = JsonSerializer.Deserialize<List<Equipo>>(resultado, options);
                return View(equipos);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.msg = "Error en la búsqueda";
                return View(new List<Equipo>());
            }
        }
    }
}