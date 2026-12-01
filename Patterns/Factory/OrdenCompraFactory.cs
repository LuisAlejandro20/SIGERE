using System;
using System.Collections.Generic;
using System.Linq;
using SIGERE.Models;

namespace SIGERE.Patterns.Factory
{
    /// <summary>
    /// Patrón Creacional: Factory Method.
    /// Define la fábrica base para construir órdenes de compra con distintas reglas de cálculo.
    /// </summary>
    public abstract class OrdenCompraFactory
    {
        public abstract string TipoOrden { get; }

        public OrdenCompra CrearOrden(int idProveedor, int idUsuario, List<RefaccionStockCritico> refacciones)
        {
            if (idProveedor <= 0)
                throw new ArgumentOutOfRangeException(nameof(idProveedor), "Proveedor inválido.");
            if (idUsuario <= 0)
                throw new ArgumentOutOfRangeException(nameof(idUsuario), "Usuario solicitante inválido.");
            if (refacciones == null || refacciones.Count == 0)
                throw new ArgumentException("Debe incluir al menos una refacción en la orden.");
            if (refacciones.Any(r => r.IdProveedor != idProveedor))
                throw new InvalidOperationException("Todas las refacciones deben pertenecer al mismo proveedor.");

            var orden = new OrdenCompra
            {
                IdProveedor = idProveedor,
                IdUsuario = idUsuario,
                FechaEmision = DateTime.Now,
                Estado = "Pendiente",
                TipoOrden = TipoOrden
            };

            foreach (var item in refacciones)
            {
                int cantidad = CalcularCantidadSolicitada(item);
                if (cantidad <= 0)
                    throw new InvalidOperationException($"La cantidad calculada para {item.Clave} debe ser mayor a cero.");

                decimal subtotal = cantidad * item.CostoCompra;
                orden.Detalles.Add(new DetalleOrdenCompra
                {
                    IdProducto = item.IdProducto,
                    ClaveProducto = item.Clave,
                    NombreProducto = item.Nombre,
                    CantidadSolicitada = cantidad,
                    CostoUnitario = item.CostoCompra,
                    Subtotal = subtotal
                });
            }

            orden.Total = orden.Detalles.Sum(d => d.Subtotal);
            return orden;
        }

        protected abstract int CalcularCantidadSolicitada(RefaccionStockCritico item);
    }

    public class OrdenAutomaticaStockMaximoFactory : OrdenCompraFactory
    {
        public override string TipoOrden => "Automática (Stock Máximo)";

        protected override int CalcularCantidadSolicitada(RefaccionStockCritico item)
        {
            return item.StockMaximo > item.StockActual
                ? item.StockMaximo - item.StockActual
                : (item.StockMinimo - item.StockActual) + 1;
        }
    }

    public class OrdenManualPersonalizadaFactory : OrdenCompraFactory
    {
        public override string TipoOrden => "Manual Personalizada";

        protected override int CalcularCantidadSolicitada(RefaccionStockCritico item)
        {
            return item.CantidadManual > 0 ? item.CantidadManual : item.CantidadSugerida;
        }
    }
}
