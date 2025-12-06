using ObligatorioP3.Aplicacion.DTOs.DTOsUsuario;
using ObligatorioP3.Aplicacion.ICasosUso.ICUUsuario;
using ObligatorioP3.LogicaNegocio.InterfacesRepositorios;
using ObligatorioP3.LogicaNegocio.CustomExceptions.CECompartidos;
using System.Collections.Generic;
using System.Linq;

namespace ObligatorioP3.Aplicacion.CasosUso.CUUsuario
{
    public class CUUsuariosSuperanMonto : ICUUsuariosSuperanMonto
    {
        private IRepositorioUsuario _repoUsuario;
        private IRepositorioPago _repoPago;

        public CUUsuariosSuperanMonto(IRepositorioUsuario repoUsuario, IRepositorioPago repoPago)
        {
            _repoUsuario = repoUsuario;
            _repoPago = repoPago;
        }

        public List<DTOUsuarioMonto> ObtenerUsuariosSuperanMonto(decimal monto)
        {
            if (monto < 0)
                throw new DatosInvalidosException("El monto debe ser positivo");

            var usuarios = _repoUsuario.FindAll();
            var resultado = new List<DTOUsuarioMonto>();

            foreach (var usuario in usuarios)
            {
                // Obtener todos los pagos del usuario
                var pagosUsuario = _repoPago.FindByUsuarioId(usuario.Id);

                // Calcular total gastado
                decimal totalGastado = pagosUsuario.Sum(p => p.Monto);

                if (totalGastado > monto)
                {
                    resultado.Add(new DTOUsuarioMonto
                    {
                        UsuarioId = usuario.Id,
                        NombreCompleto = $"{usuario.NombreCompleto.Nombre} {usuario.NombreCompleto.Apellido}",
                        Email = usuario.Email.Valor,
                        Rol = usuario.Rol?.Nombre, 
                        TotalPagado = totalGastado 
                    });
                }
            }

            return resultado.OrderByDescending(u => u.TotalPagado).ToList(); 
        }
    }
}