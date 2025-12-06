using ObligatorioP3.LogicaNegocio.Entidades;

namespace ObligatorioP3.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioRol
    {
        Rol FindByNombre(string nombre);
        Rol FindById(int id);
        List<Rol> FindAll();
    }
}