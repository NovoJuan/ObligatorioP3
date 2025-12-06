using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.Logica.AccesoDatos;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ObligatorioP3.Logica.AccesoDatos.Repositorios
{
    public class RepositorioPago : IRepositorioPago
    {
        private ApplicationDbContext _context;

        public RepositorioPago(ApplicationDbContext context)
        {
            _context = context;
        }

        public int Add(Pago nuevo)
        {
            _context.Pagos.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        public List<Pago> FindAll()
        {
            return _context.Pagos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.NombreCompleto)
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.Email)
                .Include(p => p.Usuario.Rol)
                .Include(p => p.Usuario.Equipo)
                .Include(p => p.TipoGasto)
                .ToList();
        }

        public Pago FindById(int id)
        {
            return _context.Pagos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.NombreCompleto)
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.Email)
                .Include(p => p.Usuario.Rol)
                .Include(p => p.Usuario.Equipo)
                .Include(p => p.TipoGasto)
                .Where(p => p.Id == id)
                .FirstOrDefault();
        }

        public List<Pago> FindByUsuarioId(int usuarioId)
        {
            return _context.Pagos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.NombreCompleto)
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.Email)
                .Include(p => p.Usuario.Rol)
                .Include(p => p.Usuario.Equipo)
                .Include(p => p.TipoGasto)
                .Where(p => p.UsuarioId == usuarioId)
                .ToList();
        }

        public List<Pago> FindByMesAnio(int mes, int anio)
        {
            return _context.Pagos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.NombreCompleto)
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.Email)
                .Include(p => p.Usuario.Rol)
                .Include(p => p.Usuario.Equipo)
                .Include(p => p.TipoGasto)
                .Where(p => p.FechaCreacion.Month == mes && p.FechaCreacion.Year == anio)
                .ToList();
        }

        public void Remove(int id)
        {
            Pago pago = FindById(id);
            if (pago != null)
            {
                _context.Pagos.Remove(pago);
                _context.SaveChanges();
            }
        }

        public void Update(Pago obj)
        {
            _context.Pagos.Update(obj);
            _context.SaveChanges();
        }


        // En RepositorioPago.cs - Agregar este método
        public List<Equipo> ObtenerEquiposConPagosUnicosSuperioresA(decimal monto)
        {
            return _context.Pagos
                .OfType<PagoUnico>() // Solo pagos únicos
                .Include(p => p.Usuario)
                    .ThenInclude(u => u.Equipo)
                .Where(p => p.Monto > monto)
                .Select(p => p.Usuario.Equipo)
                .Distinct()
                .OrderByDescending(e => e.Nombre)
                .ToList();
        }
    }
}