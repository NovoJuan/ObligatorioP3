using ClienteHttpObligatorio.Models;
using Microsoft.AspNetCore.Mvc;
using NuGet.Protocol.Plugins;
using System.Text;
using System.Text.Json;

namespace ClienteHttpObligatorio.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = new Uri("https://localhost:7061/api/");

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
        public async Task<IActionResult> Login(DtoLogin dto)
        {
            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("auth/login", content);

            if (response.IsSuccessStatusCode)
            {
                string resultado = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(resultado, options);

                HttpContext.Session.SetString("Token", loginResponse.Token);
                HttpContext.Session.SetString("NombreCompleto", loginResponse.NombreCompleto);
                HttpContext.Session.SetString("Email", loginResponse.Email);
                HttpContext.Session.SetString("Rol", loginResponse.Rol);
                HttpContext.Session.SetString("Equipo", loginResponse.Equipo);
                HttpContext.Session.SetInt32("UserId", loginResponse.Id);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.msg = "Error en los datos";
                return View();
            }
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
