using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public class OrdenCompraDAO : IOrdenCompraDAO
    {
        public List<RefaccionStockCritico> ObtenerProductosEnStockCritico()
        {
            var criticas = new List<RefaccionStockCritico>();
            const string query = @"
                SELECT p.IdProducto, p.CLAVE, p.NOMBRE, p.IdProveedor, pr.NOMBRE AS NombreProveedor,
                       p.EXISTENCIA, p.STOCK_MINIMO, p.STOCK_MAXIMO, p.COSTO_COMPRA
                FROM Productos p
                INNER JOIN Proveedores pr ON p.IdProveedor = pr.IdProveedor
                WHERE p.ESTATUS = 'Activo'
                  AND p.EXISTENCIA <= p.STOCK_MINIMO
                ORDER BY pr.NOMBRE ASC, p.EXISTENCIA ASC;";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var item = new RefaccionStockCritico
                {
                    IdProducto = Convert.ToInt32(dr["IdProducto"]),
                    Clave = dr["CLAVE"].ToString() ?? string.Empty,
                    Nombre = dr["NOMBRE"].ToString() ?? string.Empty,
                    IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                    NombreProveedor = dr["NombreProveedor"].ToString() ?? string.Empty,
                    StockActual = Convert.ToInt32(dr["EXISTENCIA"]),
                    StockMinimo = Convert.ToInt32(dr["STOCK_MINIMO"]),
                    StockMaximo = Convert.ToInt32(dr["STOCK_MAXIMO"]),
                    CostoCompra = Convert.ToDecimal(dr["COSTO_COMPRA"])
                };
                item.CantidadManual = item.CantidadSugerida;
                criticas.Add(item);
            }

            return criticas;
        }

        public int RegistrarOrdenConDetalles(OrdenCompra orden)
        {
            const string insertOrden = @"
                INSERT INTO OrdenesCompra (FechaCreacion, IdProveedor, IdUsuario, Estado, Total)
                OUTPUT INSERTED.IdOrdenCompra
                VALUES (@Fecha, @IdProveedor, @IdUsuario, @Estado, @Total);";

            const string insertDetalle = @"
                INSERT INTO DetalleOrdenCompra (IdOrdenCompra, IdProducto, Cantidad, CostoUnitario, Subtotal)
                VALUES (@IdOrdenCompra, @IdProducto, @Cantidad, @CostoUnitario, @Subtotal);";

            using SqlConnection conn = ConexionBD.CrearConexion();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                int idOrden;
                using (SqlCommand cmdOrden = new SqlCommand(insertOrden, conn, tx))
                {
                    cmdOrden.Parameters.AddWithValue("@Fecha", orden.FechaEmision);
                    cmdOrden.Parameters.AddWithValue("@IdProveedor", orden.IdProveedor);
                    cmdOrden.Parameters.AddWithValue("@IdUsuario", orden.IdUsuario);
                    cmdOrden.Parameters.AddWithValue("@Estado", orden.Estado);
                    cmdOrden.Parameters.AddWithValue("@Total", orden.Total);
                    idOrden = Convert.ToInt32(cmdOrden.ExecuteScalar());
                }

                foreach (var d in orden.Detalles)
                {
                    using SqlCommand cmdDet = new SqlCommand(insertDetalle, conn, tx);
                    cmdDet.Parameters.AddWithValue("@IdOrdenCompra", idOrden);
                    cmdDet.Parameters.AddWithValue("@IdProducto", d.IdProducto);
                    cmdDet.Parameters.AddWithValue("@Cantidad", d.CantidadSolicitada);
                    cmdDet.Parameters.AddWithValue("@CostoUnitario", d.CostoUnitario);
                    cmdDet.Parameters.AddWithValue("@Subtotal", d.Subtotal);
                    cmdDet.ExecuteNonQuery();
                }

                tx.Commit();
                orden.IdOrdenCompra = idOrden;
                return idOrden;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public List<OrdenCompra> ObtenerOrdenesRegistradas()
        {
            var lista = new List<OrdenCompra>();
            const string query = @"
                SELECT o.IdOrdenCompra, o.FechaCreacion, o.IdProveedor, pr.NOMBRE AS NombreProveedor,
                       o.IdUsuario, o.Estado, o.Total
                FROM OrdenesCompra o
                INNER JOIN Proveedores pr ON o.IdProveedor = pr.IdProveedor
                ORDER BY o.FechaCreacion DESC;";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new OrdenCompra
                {
                    IdOrdenCompra = Convert.ToInt32(dr["IdOrdenCompra"]),
                    FechaEmision = Convert.ToDateTime(dr["FechaCreacion"]),
                    IdProveedor = Convert.ToInt32(dr["IdProveedor"]),
                    NombreProveedor = dr["NombreProveedor"].ToString() ?? string.Empty,
                    IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                    Estado = dr["Estado"].ToString() ?? string.Empty,
                    Total = Convert.ToDecimal(dr["Total"])
                });
            }

            return lista;
        }

        public bool ActualizarEstadoOrden(int idOrdenCompra, string nuevoEstado)
        {
            const string query = "UPDATE OrdenesCompra SET Estado = @Estado WHERE IdOrdenCompra = @IdOrden;";
            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
            cmd.Parameters.AddWithValue("@IdOrden", idOrdenCompra);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
