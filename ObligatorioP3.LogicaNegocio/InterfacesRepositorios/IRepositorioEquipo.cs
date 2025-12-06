using ObligatorioP3.LogicaNegocio.Entidades;
using System.Collections.Generic;

namespace ObligatorioP3.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioEquipo
    {
        int Add(Equipo nuevo);
        List<Equipo> FindAll();
        Equipo FindById(int id);
        void Remove(int id);
        void Update(Equipo obj);
    }
}