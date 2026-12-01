using System;
using System.Collections.Generic;

namespace SIGERE.Models
{
    public class Venta
    {
        public int IdVenta { get; set; }
        public int IdUsuario { get; set; }
        public string NombreVendedor { get; set; } = string.Empty;
        public DateTime FechaVenta { get; set; } = DateTime.Now;
        public string TipoCliente { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Descuento { get; set; }
        public decimal Total { get; set; }
        public string MetodoPago { get; set; } = "Pendiente";
        public string ReferenciaPago { get; set; } = string.Empty;
        public string Estatus { get; set; } = "Pendiente";
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}
