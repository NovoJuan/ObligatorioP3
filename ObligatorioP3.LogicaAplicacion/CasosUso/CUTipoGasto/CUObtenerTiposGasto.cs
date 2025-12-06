using ObligatorioP3.Aplicacion.DTOs.DTOsTipoGasto;
using ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using System.Collections.Generic;

namespace ObligatorioP3.Aplicacion.CasosUso.CUTipoGasto
{
    public class CUObtenerTiposGasto : ICUObtenerTiposGasto
    {
        private IRepositorioTipoGasto _repoTipoGasto;

        public CUObtenerTiposGasto(IRepositorioTipoGasto repoTipoGasto)
        {
            _repoTipoGasto = repoTipoGasto;
        }

        public List<DTOTipoGasto> ObtenerTiposGasto()
        {
            var tiposGasto = _repoTipoGasto.FindAll();
            return MapperTipoGasto.ToListDTOTipoGasto(tiposGasto);
        }
    }
}