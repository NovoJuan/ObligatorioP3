
using ObligatorioP3.LogicaNegocio.Entidades;
using System.Collections.Generic;

namespace ObligatorioP3.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioAuditoria
    {
        int Add(Auditoria nuevo);
        List<Auditoria> FindAll();
        List<Auditoria> FindByTipoGastoId(int tipoGastoId);
    }
}