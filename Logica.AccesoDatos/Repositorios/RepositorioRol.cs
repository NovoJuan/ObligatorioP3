using Microsoft.EntityFrameworkCore;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.Logica.AccesoDatos;
using ObligatorioP3.LogicaNegocio.Entidades;

namespace ObligatorioP3.Logica.AccesoDatos.Repositorios
{
    public class RepositorioRol : IRepositorioRol
    {
        private ApplicationDbContext _context;

        public RepositorioRol(ApplicationDbContext context)
        {
            _context = context;
        }

        public Rol FindByNombre(string nombre)
        {
            return _context.Roles
                .FirstOrDefault(r => r.Nombre == nombre);
        }

        public Rol FindById(int id)
        {
            return _context.Roles.Find(id);
        }

        public List<Rol> FindAll()
        {
            return _context.Roles.ToList();
        }
    }
}