using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public class InventarioDAO : IInventarioDAO
    {
        public List<Refaccion> BuscarRefacciones(string filtroTexto, string categoria, string estadoStock)
        {
            var lista = new List<Refaccion>();

            const string query = @"
                SELECT IdProducto, CLAVE, NOMBRE, CATEGORIA, PRECIO_VENTA, EXISTENCIA, STOCK_MINIMO, UBICACION
                FROM Productos
                WHERE ESTATUS = 'Activo'
                  AND (@texto = '' OR CLAVE LIKE @textoLike OR NOMBRE LIKE @textoLike)
                  AND (@categoria = 'Todas' OR CATEGORIA = @categoria)
                ORDER BY NOMBRE ASC";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            string txt = filtroTexto?.Trim() ?? string.Empty;
            cmd.Parameters.AddWithValue("@texto", txt);
            cmd.Parameters.AddWithValue("@textoLike", $"%{txt}%");
            cmd.Parameters.AddWithValue("@categoria", string.IsNullOrWhiteSpace(categoria) ? "Todas" : categoria);

            conn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var r = new Refaccion
                {
                    IdRefaccion = Convert.ToInt32(dr["IdProducto"]),
                    Codigo = dr["CLAVE"].ToString() ?? string.Empty,
                    Nombre = dr["NOMBRE"].ToString() ?? string.Empty,
                    Categoria = dr["CATEGORIA"].ToString() ?? string.Empty,
                    PrecioVenta = Convert.ToDecimal(dr["PRECIO_VENTA"]),
                    StockActual = Convert.ToInt32(dr["EXISTENCIA"]),
                    StockMinimo = Convert.ToInt32(dr["STOCK_MINIMO"]),
                    Ubicacion = dr["UBICACION"] != DBNull.Value ? dr["UBICACION"].ToString()! : "Sin asignar"
                };

                if (string.IsNullOrWhiteSpace(estadoStock) || estadoStock == "Todos" || r.EstadoStock == estadoStock)
                    lista.Add(r);
            }

            return lista;
        }

        public List<string> ObtenerCategorias()
        {
            var categorias = new List<string> { "Todas" };
            const string query = "SELECT DISTINCT CATEGORIA FROM Productos WHERE ESTATUS = 'Activo' AND CATEGORIA IS NOT NULL ORDER BY CATEGORIA";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();
            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                categorias.Add(dr["CATEGORIA"].ToString()!);
            }

            return categorias;
        }

        public bool RegistrarLoteRecepcion(List<ItemRecepcion> items, string tipoMovimiento, string folio, int idUsuario, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (items == null || items.Count == 0)
            {
                mensajeError = "El lote de recepción no contiene refacciones.";
                return false;
            }

            using SqlConnection conn = ConexionBD.CrearConexion();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();

            try
            {
                const string sqlUpdate = @"
                    UPDATE Productos
                    SET EXISTENCIA = EXISTENCIA + @cantidad
                    WHERE IdProducto = @idProducto";

                const string sqlInsertMov = @"
                    INSERT INTO MovimientosInventario (IdProducto, IdUsuario, TipoMovimiento, Cantidad, FolioReferencia, FechaMovimiento)
                    VALUES (@idProducto, @idUsuario, @tipo, @cantidad, @folio, GETDATE())";

                foreach (var item in items)
                {
                    if (item.CantidadRecibida <= 0)
                        throw new InvalidOperationException($"Cantidad inválida para {item.Nombre}.");

                    using (SqlCommand cmdUpd = new SqlCommand(sqlUpdate, conn, tx))
                    {
                        cmdUpd.Parameters.AddWithValue("@cantidad", item.CantidadRecibida);
                        cmdUpd.Parameters.AddWithValue("@idProducto", item.IdRefaccion);
                        int filas = cmdUpd.ExecuteNonQuery();
                        if (filas == 0)
                            throw new InvalidOperationException($"No se encontró la refacción {item.Codigo}.");
                    }

                    using (SqlCommand cmdMov = new SqlCommand(sqlInsertMov, conn, tx))
                    {
                        cmdMov.Parameters.AddWithValue("@idProducto", item.IdRefaccion);
                        cmdMov.Parameters.AddWithValue("@idUsuario", idUsuario);
                        cmdMov.Parameters.AddWithValue("@tipo", tipoMovimiento);
                        cmdMov.Parameters.AddWithValue("@cantidad", item.CantidadRecibida);
                        cmdMov.Parameters.AddWithValue("@folio", folio.Trim());
                        cmdMov.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                tx.Rollback();
                mensajeError = $"Error al procesar la recepción: {ex.Message}";
                return false;
            }
        }
    }
}
