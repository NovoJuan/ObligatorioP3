using ObligatorioP3.LogicaNegocio.Entidades;
using System.Collections.Generic;

namespace ObligatorioP3.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioTipoGasto
    {
        int Add(TipoGasto nuevo);
        List<TipoGasto> FindAll();
        TipoGasto FindById(int id);
        TipoGasto FindByNombre(string nombre);
        void Remove(int id);
        void Update(TipoGasto obj);
    }
}