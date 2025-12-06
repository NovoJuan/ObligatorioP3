using ObligatorioP3.LogicaNegocio.Entidades;
using System.Collections.Generic;

namespace ObligatorioP3.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioUsuario
    {
        int Add(Usuario nuevo);
        List<Usuario> FindAll();
        Usuario FindById(int id);
        Usuario FindByEmail(string email);
        void Remove(int id);
        void Update(Usuario obj);
    }
}