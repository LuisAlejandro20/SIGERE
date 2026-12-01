using System.Collections.Generic;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public interface IVentaDAO
    {
        int RegistrarVentaPendiente(Venta venta, out string mensajeError);
        List<Venta> ObtenerVentasPorEstatus(string estatus);
        List<DetalleVenta> ObtenerDetallesVenta(int idVenta);
        bool ConfirmarCobroYDescontarStock(int idVenta, string metodoPago, string referenciaPago, int idUsuarioCaja, out string mensajeError);
    }
}
