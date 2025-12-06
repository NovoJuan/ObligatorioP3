using ObligatorioP3.LogicaNegocio.Entidades;
using System.Collections.Generic;

namespace ObligatorioP3.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepositorioPago
    {
        int Add(Pago nuevo);
        List<Pago> FindAll();
        Pago FindById(int id);
        List<Pago> FindByUsuarioId(int usuarioId);
        List<Pago> FindByMesAnio(int mes, int anio);
        void Remove(int id);
        void Update(Pago obj);
        List<Equipo> ObtenerEquiposConPagosUnicosSuperioresA(decimal monto);

    }
}