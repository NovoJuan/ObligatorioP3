
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.Logica.AccesoDatos;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace ObligatorioP3.Logica.AccesoDatos.Repositorios
{
    public class RepositorioAuditoria : IRepositorioAuditoria
    {
        private ApplicationDbContext _context;

        public RepositorioAuditoria(ApplicationDbContext context)
        {
            _context = context;
        }

        public int Add(Auditoria nuevo)
        {
            _context.Auditorias.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        public List<Auditoria> FindAll()
        {
            return _context.Auditorias
                .Include(a => a.Usuario)
                .Include(a => a.TipoGasto)
                .ToList();
        }

        public List<Auditoria> FindByTipoGastoId(int tipoGastoId)
        {
            return _context.Auditorias
                .Include(a => a.Usuario)
                .Include(a => a.TipoGasto)
                .Where(a => a.TipoGastoId == tipoGastoId)
                .OrderByDescending(a => a.Fecha)
                .ToList();
        }
    }
}