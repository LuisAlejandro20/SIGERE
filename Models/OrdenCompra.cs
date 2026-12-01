using System;
using System.Collections.Generic;

namespace SIGERE.Models
{
    public class OrdenCompra
    {
        public int IdOrdenCompra { get; set; }
        public int IdProveedor { get; set; }
        public string NombreProveedor { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
        public DateTime FechaEmision { get; set; } = DateTime.Now;
        public string Estado { get; set; } = "Pendiente";
        public string TipoOrden { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public List<DetalleOrdenCompra> Detalles { get; set; } = new List<DetalleOrdenCompra>();
    }

    public class DetalleOrdenCompra
    {
        public int IdDetalleOrden { get; set; }
        public int IdOrdenCompra { get; set; }
        public int IdProducto { get; set; }
        public string ClaveProducto { get; set; } = string.Empty;
        public string NombreProducto { get; set; } = string.Empty;
        public int CantidadSolicitada { get; set; }
        public decimal CostoUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}
