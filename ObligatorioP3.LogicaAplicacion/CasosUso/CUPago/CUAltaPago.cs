using ObligatorioP3.Aplicacion.DTOs.DTOsPago;
using ObligatorioP3.Aplicacion.ICasosUso.ICUPago;
using ObligatorioP3.Aplicacion.Mappers;
using ObligatorioP3.LogicaNegocio.Entidades;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;

namespace ObligatorioP3.Aplicacion.CasosUso.CUPago
{
    public class CUAltaPago : ICUAltaPago
    {
        private IRepositorioPago _repoPago;
        private IRepositorioTipoGasto _repoTipoGasto;
        private IRepositorioUsuario _repoUsuario;
        private IRepositorioAuditoria _repoAuditoria;

        public CUAltaPago(IRepositorioPago repoPago,
                         IRepositorioTipoGasto repoTipoGasto,
                         IRepositorioUsuario repoUsuario,
                         IRepositorioAuditoria repoAuditoria)
        {
            _repoPago = repoPago;
            _repoTipoGasto = repoTipoGasto;
            _repoUsuario = repoUsuario;
            _repoAuditoria = repoAuditoria;
        }

        public void AltaPago(DTOAltaPago dto)
        {
            try
            {
                // Buscar TipoGasto 
                TipoGasto tipoGasto = _repoTipoGasto.FindById(dto.TipoGastoId);
                if (tipoGasto == null)
                    throw new DatosInvalidosException("Tipo de gasto no encontrado");

                // Buscar Usuario 
                Usuario usuario = _repoUsuario.FindById(dto.UsuarioId);
                if (usuario == null)
                    throw new DatosInvalidosException("Usuario no encontrado");

                
                Pago nuevo = MapperPago.FromDTOAltaPagoToPago(dto, tipoGasto, usuario);

                _repoPago.Add(nuevo);

               
                var auditoria = new Auditoria("ALTA_PAGO",
                    $"Pago creado: {dto.Descripcion} - Monto: {dto.Monto}",
                    usuario, tipoGasto);
                _repoAuditoria.Add(auditoria);
            }
            catch (DatosInvalidosException e)
            {
                throw e;
            }
        }
    }
}