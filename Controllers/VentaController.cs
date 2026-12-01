using System.Collections.Generic;
using System.Linq;
using SIGERE.DataAccess;
using SIGERE.Models;
using SIGERE.Patterns.Strategy;

namespace SIGERE.Controllers
{
    public class VentaController
    {
        private readonly IVentaDAO _ventaDAO;
        private readonly IInventarioDAO _inventarioDAO;
        private IEstrategiaDescuento _estrategiaDescuento;

        public VentaController(IVentaDAO? ventaDAO = null, IInventarioDAO? inventarioDAO = null)
        {
            _ventaDAO = ventaDAO ?? new VentaDAO();
            _inventarioDAO = inventarioDAO ?? new InventarioDAO();
            _estrategiaDescuento = new DescuentoPublicoGeneral();
        }

        public void EstablecerEstrategiaDescuento(IEstrategiaDescuento estrategia)
        {
            _estrategiaDescuento = estrategia;
        }

        public List<Refaccion> BuscarDisponibles(string filtro) =>
            _inventarioDAO.BuscarRefacciones(filtro, "Todas", "Todos")
                          .Where(r => r.StockActual > 0)
                          .ToList();

        public (decimal subtotal, decimal descuento, decimal total) CalcularTotales(List<DetalleVenta> carrito)
        {
            decimal subtotal = carrito.Sum(x => x.Subtotal);
            int piezas = carrito.Sum(x => x.Cantidad);
            decimal descuento = _estrategiaDescuento.CalcularDescuento(subtotal, piezas);
            return (subtotal, descuento, subtotal - descuento);
        }

        public int GuardarVentaPendiente(List<DetalleVenta> carrito, out string mensajeError)
        {
            if (carrito == null || carrito.Count == 0)
            {
                mensajeError = "El carrito está vacío.";
                return -1;
            }

            if (!SesionUsuario.Instancia.HaySesionActiva)
            {
                mensajeError = "No hay sesión activa.";
                return -1;
            }

            var (subtotal, descuento, total) = CalcularTotales(carrito);
            var venta = new Venta
            {
                IdUsuario = SesionUsuario.Instancia.UsuarioActual!.IdUsuario,
                TipoCliente = _estrategiaDescuento.Nombre,
                Subtotal = subtotal,
                Descuento = descuento,
                Total = total,
                Detalles = carrito
            };

            return _ventaDAO.RegistrarVentaPendiente(venta, out mensajeError);
        }
    }
}
