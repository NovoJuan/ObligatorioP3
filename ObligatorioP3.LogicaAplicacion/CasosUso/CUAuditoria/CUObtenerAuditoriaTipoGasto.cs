
using ObligatorioP3.Aplicacion.DTOs.DTOsAuditoria;
using ObligatorioP3.Aplicacion.ICasosUso.ICUAuditoria;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using System.Collections.Generic;
using System.Linq;

namespace ObligatorioP3.Aplicacion.CasosUso.CUAuditoria
{
    public class CUObtenerAuditoriaTipoGasto : ICUObtenerAuditoriaTipoGasto
    {
        private readonly IRepositorioAuditoria _repositorioAuditoria;

        public CUObtenerAuditoriaTipoGasto(IRepositorioAuditoria repositorioAuditoria)
        {
            _repositorioAuditoria = repositorioAuditoria;
        }

        public List<DTODetalleAuditoria> ObtenerAuditoriaPorTipoGasto(int tipoGastoId)
        {
            try
            {
                var auditorias = _repositorioAuditoria.FindByTipoGastoId(tipoGastoId);


               
                return auditorias
                    .Where(a => a.Operacion == "PAGO" || a.Operacion == "ALTA_PAGO")
                    .Select(a => new DTODetalleAuditoria
                    {
                        Id = a.Id,
                        Fecha = a.Fecha,
                        Descripcion = a.Descripcion,
                        UsuarioNombre = a.Usuario?.NombreCompleto?.Nombre + " " + a.Usuario?.NombreCompleto?.Apellido ?? "Usuario " + a.UsuarioId,
                        TipoGastoNombre = a.TipoGasto?.Nombre ?? "Tipo de gasto " + a.TipoGastoId
                     
                    })
                    .OrderByDescending(a => a.Fecha)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new DatosInvalidosException("Error al obtener auditoría del tipo de gasto");
            }
        }
    }
}