using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.Logica.AccesoDatos;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Logica.AccesoDatos.Repositorios
{
    public class RepositorioTipoGasto : IRepositorioTipoGasto
    {
        private ApplicationDbContext _context;

        public RepositorioTipoGasto(ApplicationDbContext context)
        {
            _context = context;
        }

        public int Add(TipoGasto nuevo)
        {
            _context.TiposGasto.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        public List<TipoGasto> FindAll()
        {
            return _context.TiposGasto.ToList();
        }

        public TipoGasto FindById(int id)
        {
            return _context.TiposGasto
                .Where(t => t.Id == id)
                .FirstOrDefault();
        }

        public TipoGasto FindByNombre(string nombre)
        {
            return _context.TiposGasto
                .Where(t => t.Nombre == nombre)
                .FirstOrDefault();
        }

        public void Remove(int id)
        {
            TipoGasto tipoGasto = FindById(id);
            if (tipoGasto != null)
            {
                // Verificar si está en uso (RF2)
                var estaEnUso = _context.Pagos.Any(p => p.TipoGastoId == id);
                if (estaEnUso)
                {
                    throw new DatosInvalidosException("No se puede eliminar el tipo de gasto porque está en uso en pagos existentes");
                }

                _context.TiposGasto.Remove(tipoGasto);
                _context.SaveChanges();
            }
        }

        public void Update(TipoGasto obj)
        {
            _context.TiposGasto.Update(obj);
            _context.SaveChanges();
        }
    }
}