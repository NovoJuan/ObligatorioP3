using ObligatorioP3.Aplicacion.DTOs.DTOsTipoGasto;
using ObligatorioP3.Aplicacion.ICasosUso.ICUTipoGasto;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUTipoGasto
{
    public class CUAltaTipoGasto : ICUAltaTipoGasto
    {
        private IRepositorioTipoGasto _repoTipoGasto;
        private IRepositorioAuditoria _repoAuditoria;
        private IRepositorioUsuario _repoUsuario;

        public CUAltaTipoGasto(IRepositorioTipoGasto repoTipoGasto,
                             IRepositorioAuditoria repoAuditoria,
                             IRepositorioUsuario repoUsuario)
        {
            _repoTipoGasto = repoTipoGasto;
            _repoAuditoria = repoAuditoria;
            _repoUsuario = repoUsuario;
        }

        public void AltaTipoGasto(DTOAltaTipoGasto nuevo)
        {
            try
            {
                // Validar que no exista el tipo de gasto
                TipoGasto buscado = _repoTipoGasto.FindByNombre(nuevo.Nombre);

                if (buscado == null)
                {
                    TipoGasto tg = MapperTipoGasto.FromDTOAltaTipoGastoToTipoGasto(nuevo);
                    _repoTipoGasto.Add(tg);

                    // REGISTRAR EN AUDITORIA - Buscar un usuario administrador para la auditoría
                    var usuarioAdmin = _repoUsuario.FindAll().FirstOrDefault(u => u.Rol.Nombre == "Administrador");
                    if (usuarioAdmin != null)
                    {
                        var auditoria = new Auditoria("ALTA", $"Tipo de gasto creado: {tg.Nombre}", usuarioAdmin, tg);
                        _repoAuditoria.Add(auditoria);
                    }
                }
                else
                {
                    throw new DatosInvalidosException("Tipo de gasto ya existe");
                }
            }
            catch (DatosInvalidosException e)
            {
                throw e;
            }
        }
    }
}