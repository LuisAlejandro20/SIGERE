using System.Collections.Generic;
using System.Text;
using SIGERE.DataAccess;
using SIGERE.Models;
using SIGERE.Patterns.Observer;
using SIGERE.Patterns.Strategy;

namespace SIGERE.Controllers
{
    public class CajaController
    {
        private readonly IVentaDAO _ventaDAO;
        private IEstrategiaPago _estrategiaPago;

        public CajaController(IVentaDAO? ventaDAO = null)
        {
            _ventaDAO = ventaDAO ?? new VentaDAO();
            _estrategiaPago = new PagoEfectivoStrategy();
        }

        public void EstablecerEstrategiaPago(IEstrategiaPago estrategia)
        {
            _estrategiaPago = estrategia;
        }

        public List<Venta> ObtenerVentas(string estatus) => _ventaDAO.ObtenerVentasPorEstatus(estatus);
        public List<DetalleVenta> ObtenerDetalles(int idVenta) => _ventaDAO.ObtenerDetallesVenta(idVenta);

        public ResultadoPago ProcesarCobro(Venta venta, decimal montoRecibido, string referencia)
        {
            if (!SesionUsuario.Instancia.HaySesionActiva)
                return new ResultadoPago { Exitoso = false, Mensaje = "No hay sesión activa." };

            ResultadoPago res = _estrategiaPago.ProcesarPago(venta.Total, montoRecibido, referencia);
            if (!res.Exitoso)
                return res;

            var usuario = SesionUsuario.Instancia.UsuarioActual!;
            if (!_ventaDAO.ConfirmarCobroYDescontarStock(venta.IdVenta, _estrategiaPago.NombreMetodo, res.Referencia, usuario.IdUsuario, out string errorBD))
            {
                return new ResultadoPago { Exitoso = false, Mensaje = errorBD };
            }

            InventarioSubject.Instancia.Notificar(new EventoInventario
            {
                TipoMovimiento = "Salida por Venta",
                FolioReferencia = $"VTA-{venta.IdVenta}",
                CantidadItemsAfectados = _ventaDAO.ObtenerDetallesVenta(venta.IdVenta).Count,
                UsuarioResponsable = usuario.Nombre
            });

            return res;
        }

        public string GenerarTextoComprobante(Venta venta, List<DetalleVenta> detalles, string metodo, string referencia, decimal cambio)
        {
            var sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("     ELECTRÓNICA ARANDA - SIGERE");
            sb.AppendLine("========================================");
            sb.AppendLine($"Folio Venta : VTA-{venta.IdVenta}");
            sb.AppendLine($"Fecha       : {venta.FechaVenta:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Vendedor    : {venta.NombreVendedor}");
            sb.AppendLine($"Tarifa      : {venta.TipoCliente}");
            sb.AppendLine("----------------------------------------");
            foreach (var d in detalles)
                sb.AppendLine($"{d.Cantidad}x {d.Nombre} ({d.PrecioUnitario:C2}) = {d.Subtotal:C2}");
            sb.AppendLine("----------------------------------------");
            sb.AppendLine($"Subtotal    : {venta.Subtotal:C2}");
            sb.AppendLine($"Descuento   : -{venta.Descuento:C2}");
            sb.AppendLine($"TOTAL       : {venta.Total:C2}");
            sb.AppendLine($"Método Pago : {metodo} ({referencia})");
            if (cambio > 0) sb.AppendLine($"Cambio      : {cambio:C2}");
            sb.AppendLine("========================================");
            sb.AppendLine("       ¡Gracias por su compra!");
            return sb.ToString();
        }
    }
}
