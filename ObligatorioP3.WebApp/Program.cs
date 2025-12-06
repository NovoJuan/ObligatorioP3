using Microsoft.EntityFrameworkCore;
using ObligatorioP3.Logica.AccesoDatos;

using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.Aplicacion.CasosUso.CUUsuario;
using ObligatorioP3.Aplicacion.CasosUso.CUTipoGasto;
using ObligatorioP3.Aplicacion.CasosUso.CUPago;
using ObligatorioP3.Logica.AccesoDatos.Repositorios;

namespace ObligatorioP3.WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // ? AGREGAR EnableRetryOnFailure AQUÍ
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString,
                    sqlServerOptions => sqlServerOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(10),
                        errorNumbersToAdd: null
                    )));

            // REPOSITORIOS PRIMERO (los casos de uso los necesitan)
            builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
            builder.Services.AddScoped<IRepositorioEquipo, RepositorioEquipo>();
            builder.Services.AddScoped<IRepositorioTipoGasto, RepositorioTipoGasto>();
            builder.Services.AddScoped<IRepositorioPago, RepositorioPago>();
            builder.Services.AddScoped<IRepositorioRol, RepositorioRol>();
            

            // CASOS DE USO DE USUARIO
            builder.Services.AddScoped<ICULogin, CULogin>();
            builder.Services.AddScoped<ICUAltaUsuario, CUAltaUsuario>();
            builder.Services.AddScoped<ICUUsuariosSuperanMonto, CUUsuariosSuperanMonto>();

            // CASOS DE USO DE TIPO GASTO
            builder.Services.AddScoped<ICUAltaTipoGasto, CUAltaTipoGasto>();
            builder.Services.AddScoped<ICUObtenerTiposGasto, CUObtenerTiposGasto>();

            // CASOS DE USO DE PAGO
            builder.Services.AddScoped<ICUAltaPago, CUAltaPago>();
            builder.Services.AddScoped<ICUListadoMensualPagos, CUListadoMensualPagos>();


            builder.Services.AddControllersWithViews();

            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

 
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Auth}/{action=Login}/{id?}");

            app.Run();
        }
    }
}