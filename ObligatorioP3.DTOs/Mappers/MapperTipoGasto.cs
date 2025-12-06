using ObligatorioP3.Aplicacion.DTOs.DTOsTipoGasto;
using ObligatorioP3.LogicaNegocio.Entidades;
using System.Collections.Generic;
using System.Linq;

namespace ObligatorioP3.Aplicacion.Mappers
{
    public static class MapperTipoGasto
    {
        public static TipoGasto FromDTOAltaTipoGastoToTipoGasto(DTOAltaTipoGasto dto)
        {
            return new TipoGasto(dto.Nombre, dto.Descripcion);
        }

        public static DTOTipoGasto FromTipoGastoToDTOTipoGasto(TipoGasto tipoGasto)
        {
            if (tipoGasto == null) return null;

            return new DTOTipoGasto
            {
                Id = tipoGasto.Id,
                Nombre = tipoGasto.Nombre,
                Descripcion = tipoGasto.Descripcion
            };
        }

        public static List<DTOTipoGasto> ToListDTOTipoGasto(List<TipoGasto> tiposGasto)
        {
            return tiposGasto.Select(t => FromTipoGastoToDTOTipoGasto(t)).ToList();
        }
    }
}