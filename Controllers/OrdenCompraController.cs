using System;
using System.Collections.Generic;
using System.Linq;
using SIGERE.DataAccess;
using SIGERE.Models;
using SIGERE.Patterns.Factory;

namespace SIGERE.Controllers
{
    public class OrdenCompraController
    {
        private static readonly HashSet<string> EstadosValidos = new()
        {
            "Pendiente", "Enviada", "Recibida", "Cancelada"
        };

        private readonly IOrdenCompraDAO _dao;

        public OrdenCompraController(IOrdenCompraDAO? dao = null)
        {
            _dao = dao ?? new OrdenCompraDAO();
        }

        public List<RefaccionStockCritico> ConsultarAlertasStockMinimo() =>
            _dao.ObtenerProductosEnStockCritico();

        public List<OrdenCompra> ConsultarOrdenes() =>
            _dao.ObtenerOrdenesRegistradas();

        public List<OrdenCompra> GenerarOrdenes(List<RefaccionStockCritico> seleccionadas, bool usarCalculoAutomatico)
        {
            if (!SesionUsuario.Instancia.HaySesionActiva)
                throw new InvalidOperationException("No hay una sesión de usuario activa.");

            if (seleccionadas == null || seleccionadas.Count == 0)
                throw new ArgumentException("Selecciona al menos una refacción para generar la orden.");

            OrdenCompraFactory factory = usarCalculoAutomatico
                ? new OrdenAutomaticaStockMaximoFactory()
                : new OrdenManualPersonalizadaFactory();

            int idUsuario = SesionUsuario.Instancia.UsuarioActual!.IdUsuario;
            var gruposPorProveedor = seleccionadas.GroupBy(r => r.IdProveedor);
            var generadas = new List<OrdenCompra>();

            foreach (var grupo in gruposPorProveedor)
            {
                var items = grupo.ToList();
                OrdenCompra orden = factory.CrearOrden(grupo.Key, idUsuario, items);
                orden.NombreProveedor = items[0].NombreProveedor;
                _dao.RegistrarOrdenConDetalles(orden);
                generadas.Add(orden);
            }

            return generadas;
        }

        public bool CambiarEstadoOrden(int idOrdenCompra, string nuevoEstado)
        {
            if (idOrdenCompra <= 0)
                throw new ArgumentOutOfRangeException(nameof(idOrdenCompra));
            if (!EstadosValidos.Contains(nuevoEstado))
                throw new ArgumentException($"Estado inválido: {nuevoEstado}.");
            return _dao.ActualizarEstadoOrden(idOrdenCompra, nuevoEstado);
        }
    }
}
