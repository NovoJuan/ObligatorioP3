
using ClienteHttpObligatorio.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ClienteHttpObligatorio.Controllers
{
    public class AdminController : Controller
    {
        private readonly HttpClient _httpClient;

        public AdminController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = new Uri("https://localhost:7061/api/");
        }

        // RF3: Reset Password - GET
        public IActionResult ResetPassword()
        {
            string token = HttpContext.Session.GetString("Token");
            string rol = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            // Validar rol manualmente - Solo Administradores
            if (rol != "Administrador")
            {
                ViewBag.msg = "Solo los Administradores pueden acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(int usuarioId)
        {
            string token = HttpContext.Session.GetString("Token");
            string rol = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            // Validar rol manualmente - Solo Administradores
            if (rol != "Administrador")
            {
                ViewBag.msg = "Solo los Administradores pueden acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.PostAsync($"admin/reset-password/{usuarioId}", null);

            if (response.IsSuccessStatusCode)
            {
                string resultado = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var resetResponse = JsonSerializer.Deserialize<ResetPassword>(resultado, options);

                ViewBag.NuevaPassword = resetResponse.NuevaPassword;
                ViewBag.msg = "Contraseña reseteada correctamente";
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.msg = "Error al resetear contraseña";
            }

            return View();
        }
        // RF7
        public IActionResult Auditoria()
        {
            string token = HttpContext.Session.GetString("Token");
            string rol = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (rol != "Administrador")
            {
                ViewBag.msg = "Solo los Administradores pueden acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Auditoria(int tipoGastoId)
        {
            string token = HttpContext.Session.GetString("Token");
            string rol = HttpContext.Session.GetString("Rol");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            if (rol != "Administrador")
            {
                ViewBag.msg = "Solo los Administradores pueden acceder a esta funcionalidad";
                return RedirectToAction("Index", "Home");
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.GetAsync($"admin/auditoria/{tipoGastoId}");

            if (response.IsSuccessStatusCode)
            {
                string resultado = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var auditoria = JsonSerializer.Deserialize<List<Auditoria>>(resultado, options);
                return View(auditoria);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Login", "Auth");
            }
            else
            {
                ViewBag.msg = "Error al obtener auditoría";
                return View(new List<Auditoria>());
            }
        }
    }
}