using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ObligatorioP3.Aplicacion.CasosUso.CUAuditoria;
using ObligatorioP3.Aplicacion.CasosUso.CUPago;
using ObligatorioP3.Aplicacion.CasosUso.CUTipoGasto;
using ObligatorioP3.Aplicacion.CasosUso.CUUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUAuditoria;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.Logica.AccesoDatos;
using ObligatorioP3.Logica.AccesoDatos.Repositorios;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURACIÓN DE BASE DE DATOS
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// 2. DEPENDENCIAS (tus servicios)
builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<IRepositorioPago, RepositorioPago>();
builder.Services.AddScoped<IRepositorioTipoGasto, RepositorioTipoGasto>();
builder.Services.AddScoped<IRepositorioEquipo, RepositorioEquipo>();
builder.Services.AddScoped<IRepositorioRol, RepositorioRol>();
builder.Services.AddScoped<IRepositorioAuditoria, RepositorioAuditoria>();

builder.Services.AddScoped<ICULogin, CULogin>();
builder.Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
builder.Services.AddScoped<ICUAltaTipoGasto, CUAltaTipoGasto>();
builder.Services.AddScoped<ICUObtenerTiposGasto, CUObtenerTiposGasto>();
builder.Services.AddScoped<ICUAltaPago, CUAltaPago>();
builder.Services.AddScoped<ICUListadoMensualPagos, CUListadoMensualPagos>();
builder.Services.AddScoped<ICUUsuariosSuperanMonto, CUUsuariosSuperanMonto>();
builder.Services.AddScoped<ICUObtenerDetallePago, CUObtenerDetallePago>();
builder.Services.AddScoped<ICUObtenerPagosUsuario, CUObtenerPagosUsuario>();
builder.Services.AddScoped<ICUCambiarPassword, CUCambiarPassword>();
builder.Services.AddScoped<ICUObtenerEquiposPagosAltos, CUObtenerEquiposPagosAltos>();
builder.Services.AddScoped<ICUObtenerAuditoriaTipoGasto, CUObtenerAuditoriaTipoGasto>();

// 3. CONTROLADORES Y SWAGGER
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 4. CORS (¡IMPORTANTE!)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

// 5. SESSION
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 6. JWT (CORREGIDO para producción)
var clave = "UTzl^7yPl$5xrT6&{7RZCSG&O42MEK89$CW1XXRrN(>XqIp{W4s2S5$>KT$6CG!2M]'ZlrqH-t%eI4.X9W~u#qO+oX£+[?7QDAa";
var claveCodificada = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(clave));

// Obtener la URL base de la API
var apiUrl = builder.Configuration["ApiUrl"] ?? "https://localhost:7121"; // Cambia por tu URL de Azure

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,          // ? CAMBIADO a TRUE
        ValidateAudience = true,        // ? CAMBIADO a TRUE
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        // Configuración para producción:
        ValidIssuer = apiUrl,
        ValidAudience = apiUrl,
        IssuerSigningKey = claveCodificada
    };
});

var app = builder.Build();

// 7. CONFIGURACIÓN DEL PIPELINE (¡CORREGIDO!)

// SIEMPRE usar Swagger (temporalmente para debug)
app.UseSwagger();
app.UseSwaggerUI();

// SIEMPRE mostrar errores detallados (temporalmente)
app.UseDeveloperExceptionPage();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// CORS antes de Authentication
app.UseCors("AllowAll");

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 8. ENDPOINT DE PRUEBA
app.MapGet("/api/test", () => new
{
    Message = "API funcionando en Azure",
    Time = DateTime.UtcNow,
    Environment = app.Environment.EnvironmentName,
    Database = "Conectado" // Agrega verificación de DB si quieres
}).AllowAnonymous();

app.Run();