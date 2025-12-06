using Microsoft.EntityFrameworkCore;
using ObligatorioP3.Logica.AccesoDatos;
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using System.Collections.Generic;
using System.Linq;

namespace ObligatorioP3.Logica.AccesoDatos.Repositorios
{
    public class RepositorioEquipo : IRepositorioEquipo
    {
        private ApplicationDbContext _context;

        public RepositorioEquipo(ApplicationDbContext context)
        {
            _context = context;
        }

        public int Add(Equipo nuevo)
        {
            _context.Equipos.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        public List<Equipo> FindAll()
        {
            return _context.Equipos.ToList();
        }

        public Equipo FindById(int id)
        {
            return _context.Equipos
                .Where(e => e.Id == id)
                .FirstOrDefault();
        }

        public void Remove(int id)
        {
            Equipo equipo = FindById(id);
            if (equipo != null)
            {
                _context.Equipos.Remove(equipo);
                _context.SaveChanges();
            }
        }

        public void Update(Equipo obj)
        {
            _context.Equipos.Update(obj);
            _context.SaveChanges();
        }
    }
}