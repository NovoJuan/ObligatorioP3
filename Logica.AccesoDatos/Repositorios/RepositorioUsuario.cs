using Microsoft.EntityFrameworkCore;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.Logica.AccesoDatos;
using ObligatorioP3.LogicaNegocio.Entidades;

namespace ObligatorioP3.Logica.AccesoDatos.Repositorios
{
    public class RepositorioUsuario : IRepositorioUsuario
    {
        private ApplicationDbContext _context;

        public RepositorioUsuario(ApplicationDbContext context)
        {
            _context = context;
        }

        public int Add(Usuario nuevo)
        {
            _context.Usuarios.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        public List<Usuario> FindAll()
        {
            return _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Equipo)
                .ToList();
        }

        public Usuario FindById(int id)
        {
            return _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Equipo)
                .Where(u => u.Id == id)
                .FirstOrDefault();
        }

        public Usuario FindByEmail(string email)
        {
            // BUSCAR de forma MÁS AGRESIVA
            var usuario = _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Equipo)
                .Where(u => u.Email.Valor.Trim().ToLower() == email.Trim().ToLower())
                .FirstOrDefault();

            // Si no encuentra con Include, buscar SIN Include y cargar manualmente
            if (usuario == null)
            {
                usuario = _context.Usuarios
                    .Where(u => u.Email.Valor.Trim().ToLower() == email.Trim().ToLower())
                    .FirstOrDefault();

                if (usuario != null)
                {
                    // Cargar relaciones MANUALMENTE
                    usuario.Rol = _context.Roles.Find(usuario.RolId);
                    usuario.Equipo = _context.Equipos.Find(usuario.EquipoId);
                }
            }

            return usuario;
        }

        public void Remove(int id)
        {
            Usuario usuario = FindById(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                _context.SaveChanges();
            }
        }

        public void Update(Usuario obj)
        {
            _context.Usuarios.Update(obj);
            _context.SaveChanges();
        }
    }
}