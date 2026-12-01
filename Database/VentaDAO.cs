using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public class VentaDAO : IVentaDAO
    {
        public int RegistrarVentaPendiente(Venta venta, out string mensajeError)
        {
            mensajeError = string.Empty;

            using SqlConnection conn = ConexionBD.CrearConexion();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                const string sqlVenta = @"
                    INSERT INTO Ventas (idUsuario, FECHA_VENTA, TIPO_CLIENTE, SUBTOTAL, DESCUENTO, TOTAL, METODO_PAGO, REFERENCIA_PAGO, ESTATUS)
                    OUTPUT INSERTED.idVenta
                    VALUES (@idUsuario, GETDATE(), @tipoCliente, @subtotal, @descuento, @total, 'Pendiente', '', 'Pendiente')";

                int idVenta;
                using (SqlCommand cmd = new SqlCommand(sqlVenta, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@idUsuario", venta.IdUsuario);
                    cmd.Parameters.AddWithValue("@tipoCliente", venta.TipoCliente);
                    cmd.Parameters.AddWithValue("@subtotal", venta.Subtotal);
                    cmd.Parameters.AddWithValue("@descuento", venta.Descuento);
                    cmd.Parameters.AddWithValue("@total", venta.Total);
                    idVenta = Convert.ToInt32(cmd.ExecuteScalar());
                }

                const string sqlDetalle = @"
                    INSERT INTO DetalleVentas (idVenta, idProducto, CANTIDAD, PRECIO_UNITARIO, SUBTOTAL)
                    VALUES (@idVenta, @idProducto, @cantidad, @precio, @subtotal)";

                foreach (var d in venta.Detalles)
                {
                    using SqlCommand cmdDet = new SqlCommand(sqlDetalle, conn, tx);
                    cmdDet.Parameters.AddWithValue("@idVenta", idVenta);
                    cmdDet.Parameters.AddWithValue("@idProducto", d.IdRefaccion);
                    cmdDet.Parameters.AddWithValue("@cantidad", d.Cantidad);
                    cmdDet.Parameters.AddWithValue("@precio", d.PrecioUnitario);
                    cmdDet.Parameters.AddWithValue("@subtotal", d.Subtotal);
                    cmdDet.ExecuteNonQuery();
                }

                tx.Commit();
                return idVenta;
            }
            catch (Exception ex)
            {
                tx.Rollback();
                mensajeError = $"Error al registrar la venta: {ex.Message}";
                return -1;
            }
        }

        public List<Venta> ObtenerVentasPorEstatus(string estatus)
        {
            var lista = new List<Venta>();
            const string sql = @"
                SELECT v.idVenta, v.idUsuario, u.NOMBRE AS NombreVendedor, v.FECHA_VENTA,
                       v.TIPO_CLIENTE, v.SUBTOTAL, v.DESCUENTO, v.TOTAL,
                       v.METODO_PAGO, v.REFERENCIA_PAGO, v.ESTATUS
                FROM Ventas v
                INNER JOIN Usuarios u ON v.idUsuario = u.idUsuario
                WHERE v.ESTATUS = @estatus
                ORDER BY v.FECHA_VENTA DESC";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@estatus", estatus);

            conn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Venta
                {
                    IdVenta = Convert.ToInt32(dr["idVenta"]),
                    IdUsuario = Convert.ToInt32(dr["idUsuario"]),
                    NombreVendedor = dr["NombreVendedor"].ToString() ?? string.Empty,
                    FechaVenta = Convert.ToDateTime(dr["FECHA_VENTA"]),
                    TipoCliente = dr["TIPO_CLIENTE"].ToString() ?? string.Empty,
                    Subtotal = Convert.ToDecimal(dr["SUBTOTAL"]),
                    Descuento = Convert.ToDecimal(dr["DESCUENTO"]),
                    Total = Convert.ToDecimal(dr["TOTAL"]),
                    MetodoPago = dr["METODO_PAGO"].ToString() ?? string.Empty,
                    ReferenciaPago = dr["REFERENCIA_PAGO"].ToString() ?? string.Empty,
                    Estatus = dr["ESTATUS"].ToString() ?? string.Empty
                });
            }

            return lista;
        }

        public List<DetalleVenta> ObtenerDetallesVenta(int idVenta)
        {
            var detalles = new List<DetalleVenta>();
            const string sql = @"
                SELECT d.idProducto, p.CLAVE, p.NOMBRE, d.CANTIDAD, d.PRECIO_UNITARIO
                FROM DetalleVentas d
                INNER JOIN Productos p ON d.idProducto = p.IdProducto
                WHERE d.idVenta = @idVenta";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@idVenta", idVenta);

            conn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                detalles.Add(new DetalleVenta
                {
                    IdRefaccion = Convert.ToInt32(dr["idProducto"]),
                    Codigo = dr["CLAVE"].ToString() ?? string.Empty,
                    Nombre = dr["NOMBRE"].ToString() ?? string.Empty,
                    Cantidad = Convert.ToInt32(dr["CANTIDAD"]),
                    PrecioUnitario = Convert.ToDecimal(dr["PRECIO_UNITARIO"])
                });
            }

            return detalles;
        }

        public bool ConfirmarCobroYDescontarStock(int idVenta, string metodoPago, string referenciaPago, int idUsuarioCaja, out string mensajeError)
        {
            mensajeError = string.Empty;

            using SqlConnection conn = ConexionBD.CrearConexion();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                const string sqlPagar = @"
                    UPDATE Ventas
                    SET METODO_PAGO = @metodo, REFERENCIA_PAGO = @ref, ESTATUS = 'Pagada'
                    WHERE idVenta = @idVenta AND ESTATUS = 'Pendiente'";

                using (SqlCommand cmdPagar = new SqlCommand(sqlPagar, conn, tx))
                {
                    cmdPagar.Parameters.AddWithValue("@metodo", metodoPago);
                    cmdPagar.Parameters.AddWithValue("@ref", referenciaPago);
                    cmdPagar.Parameters.AddWithValue("@idVenta", idVenta);
                    if (cmdPagar.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("La venta ya fue cobrada anteriormente o no existe.");
                }

                var detalles = new List<DetalleVenta>();
                const string sqlDetalles = @"
                    SELECT d.idProducto, p.CLAVE, p.NOMBRE, d.CANTIDAD, d.PRECIO_UNITARIO
                    FROM DetalleVentas d
                    INNER JOIN Productos p ON d.idProducto = p.IdProducto
                    WHERE d.idVenta = @idVenta";

                using (SqlCommand cmdDet = new SqlCommand(sqlDetalles, conn, tx))
                {
                    cmdDet.Parameters.AddWithValue("@idVenta", idVenta);
                    using SqlDataReader dr = cmdDet.ExecuteReader();
                    while (dr.Read())
                    {
                        detalles.Add(new DetalleVenta
                        {
                            IdRefaccion = Convert.ToInt32(dr["idProducto"]),
                            Codigo = dr["CLAVE"].ToString() ?? string.Empty,
                            Nombre = dr["NOMBRE"].ToString() ?? string.Empty,
                            Cantidad = Convert.ToInt32(dr["CANTIDAD"]),
                            PrecioUnitario = Convert.ToDecimal(dr["PRECIO_UNITARIO"])
                        });
                    }
                }

                if (detalles.Count == 0)
                    throw new InvalidOperationException("La venta no tiene artículos registrados.");

                const string sqlDescontar = @"
                    UPDATE Productos
                    SET EXISTENCIA = EXISTENCIA - @cantidad
                    WHERE IdProducto = @idProducto AND EXISTENCIA >= @cantidad";

                const string sqlMov = @"
                    INSERT INTO MovimientosInventario (IdProducto, IdUsuario, TipoMovimiento, Cantidad, FolioReferencia, FechaMovimiento)
                    VALUES (@idProducto, @idUsuario, 'Salida por Venta', @cantidad, @folio, GETDATE())";

                foreach (var d in detalles)
                {
                    using (SqlCommand cmdStock = new SqlCommand(sqlDescontar, conn, tx))
                    {
                        cmdStock.Parameters.AddWithValue("@cantidad", d.Cantidad);
                        cmdStock.Parameters.AddWithValue("@idProducto", d.IdRefaccion);
                        int filas = cmdStock.ExecuteNonQuery();
                        if (filas == 0)
                            throw new InvalidOperationException($"Stock insuficiente para la refacción {d.Nombre}.");
                    }

                    using (SqlCommand cmdMov = new SqlCommand(sqlMov, conn, tx))
                    {
                        cmdMov.Parameters.AddWithValue("@idProducto", d.IdRefaccion);
                        cmdMov.Parameters.AddWithValue("@idUsuario", idUsuarioCaja);
                        cmdMov.Parameters.AddWithValue("@cantidad", d.Cantidad);
                        cmdMov.Parameters.AddWithValue("@folio", $"VTA-{idVenta}");
                        cmdMov.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tx.Rollback();
                mensajeError = ex.Message;
                return false;
            }
        }
    }
}
