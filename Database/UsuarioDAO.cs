using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public class UsuarioDAO : IUsuarioDAO
    {
        public Usuario? Autenticar(string nombreUsuario, string passwordIngresada)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(passwordIngresada))
                throw new ArgumentException("El usuario y la contraseña no pueden estar vacíos.");

            const string query = @"
                SELECT idUsuario, NOMBRE, USUARIO, PASSWORD, ROL, CORREO_ELECTRONICO, TELEFONO, ESTATUS, FECHA_ALTA
                FROM Usuarios
                WHERE USUARIO = @usuario";

            Usuario? usuario = null;
            bool requiereRehash = false;

            using (SqlConnection connection = ConexionBD.CrearConexion())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@usuario", nombreUsuario.Trim().ToLowerInvariant());

                connection.Open();
                using SqlDataReader reader = command.ExecuteReader();

                if (!reader.Read())
                    return null;

                string passwordAlmacenada = reader["PASSWORD"].ToString() ?? string.Empty;
                bool credencialesValidas;

                try
                {
                    credencialesValidas = BCrypt.Net.BCrypt.Verify(passwordIngresada, passwordAlmacenada);
                }
                catch (BCrypt.Net.SaltParseException)
                {
                    credencialesValidas = passwordIngresada == passwordAlmacenada;
                    requiereRehash = credencialesValidas;
                }

                if (!credencialesValidas)
                    return null;

                usuario = new Usuario
                {
                    IdUsuario = Convert.ToInt32(reader["idUsuario"]),
                    Nombre = reader["NOMBRE"].ToString() ?? string.Empty,
                    NombreUsuario = reader["USUARIO"].ToString() ?? string.Empty,
                    Rol = reader["ROL"].ToString() ?? string.Empty,
                    CorreoElectronico = reader["CORREO_ELECTRONICO"] != DBNull.Value ? reader["CORREO_ELECTRONICO"].ToString()! : string.Empty,
                    Telefono = reader["TELEFONO"] != DBNull.Value ? reader["TELEFONO"].ToString()! : string.Empty,
                    Estatus = reader["ESTATUS"].ToString() ?? "Inactivo",
                    FechaAlta = Convert.ToDateTime(reader["FECHA_ALTA"])
                };
            }

            if (usuario.Estatus != "Activo")
                throw new UnauthorizedAccessException("Tu cuenta se encuentra inactiva. Contacta al gerente.");

            if (requiereRehash)
            {
                const string sqlRehash = "UPDATE Usuarios SET PASSWORD = @Password WHERE idUsuario = @IdUsuario;";
                using SqlConnection connUpd = ConexionBD.CrearConexion();
                using SqlCommand cmdUpd = new SqlCommand(sqlRehash, connUpd);
                cmdUpd.Parameters.AddWithValue("@Password", BCrypt.Net.BCrypt.HashPassword(passwordIngresada, workFactor: 12));
                cmdUpd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
                connUpd.Open();
                cmdUpd.ExecuteNonQuery();
            }

            return usuario;
        }

        public bool RecuperarAcceso(string datoContacto, out string mensajeResultado)
        {
            if (string.IsNullOrWhiteSpace(datoContacto))
            {
                mensajeResultado = "Ingresa un correo electrónico o teléfono válido.";
                return false;
            }

            const string query = @"
                SELECT NOMBRE, USUARIO, ESTATUS
                FROM Usuarios
                WHERE CORREO_ELECTRONICO = @dato OR TELEFONO = @dato";

            using SqlConnection connection = ConexionBD.CrearConexion();
            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@dato", datoContacto.Trim());

            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.Read())
            {
                mensajeResultado = "No se encontró ninguna cuenta asociada a ese correo o teléfono.";
                return false;
            }

            string estatus = reader["ESTATUS"].ToString() ?? "Inactivo";
            if (estatus != "Activo")
            {
                mensajeResultado = "La cuenta existe pero está inactiva. Contacta al gerente.";
                return false;
            }

            string nombre = reader["NOMBRE"].ToString() ?? string.Empty;
            string user = reader["USUARIO"].ToString() ?? string.Empty;
            mensajeResultado = $"Solicitud enviada para {nombre} (usuario: {user}). Revisa tu medio de contacto registrado.";
            return true;
        }

        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            const string query = @"
                SELECT idUsuario, NOMBRE, USUARIO, ROL, CORREO_ELECTRONICO, TELEFONO, ESTATUS, FECHA_ALTA
                FROM Usuarios
                ORDER BY NOMBRE ASC;";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Usuario
                {
                    IdUsuario = Convert.ToInt32(dr["idUsuario"]),
                    Nombre = dr["NOMBRE"].ToString() ?? string.Empty,
                    NombreUsuario = dr["USUARIO"].ToString() ?? string.Empty,
                    Rol = dr["ROL"].ToString() ?? string.Empty,
                    CorreoElectronico = dr["CORREO_ELECTRONICO"] != DBNull.Value ? dr["CORREO_ELECTRONICO"].ToString()! : string.Empty,
                    Telefono = dr["TELEFONO"] != DBNull.Value ? dr["TELEFONO"].ToString()! : string.Empty,
                    Estatus = dr["ESTATUS"].ToString() ?? "Activo",
                    FechaAlta = Convert.ToDateTime(dr["FECHA_ALTA"])
                });
            }
            return lista;
        }

        public int CrearUsuario(Usuario usuario)
        {
            const string query = @"
                INSERT INTO Usuarios (NOMBRE, USUARIO, PASSWORD, ROL, CORREO_ELECTRONICO, TELEFONO, ESTATUS, FECHA_ALTA)
                OUTPUT INSERTED.idUsuario
                VALUES (@Nombre, @Usuario, @Password, @Rol, @Correo, @Telefono, @Estatus, GETDATE());";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@Usuario", usuario.NombreUsuario);
            cmd.Parameters.AddWithValue("@Password", usuario.Password);
            cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(usuario.CorreoElectronico) ? DBNull.Value : usuario.CorreoElectronico);
            cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(usuario.Telefono) ? DBNull.Value : usuario.Telefono);
            cmd.Parameters.AddWithValue("@Estatus", usuario.Estatus);

            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool ActualizarUsuario(Usuario usuario, string? nuevaPasswordPlano)
        {
            bool cambiarPass = !string.IsNullOrWhiteSpace(nuevaPasswordPlano);
            string query = cambiarPass
                ? @"UPDATE Usuarios
                    SET NOMBRE = @Nombre, USUARIO = @Usuario, PASSWORD = @Password, ROL = @Rol,
                        CORREO_ELECTRONICO = @Correo, TELEFONO = @Telefono, ESTATUS = @Estatus
                    WHERE idUsuario = @IdUsuario;"
                : @"UPDATE Usuarios
                    SET NOMBRE = @Nombre, USUARIO = @Usuario, ROL = @Rol,
                        CORREO_ELECTRONICO = @Correo, TELEFONO = @Telefono, ESTATUS = @Estatus
                    WHERE idUsuario = @IdUsuario;";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdUsuario", usuario.IdUsuario);
            cmd.Parameters.AddWithValue("@Nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@Usuario", usuario.NombreUsuario);
            cmd.Parameters.AddWithValue("@Rol", usuario.Rol);
            cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(usuario.CorreoElectronico) ? DBNull.Value : usuario.CorreoElectronico);
            cmd.Parameters.AddWithValue("@Telefono", string.IsNullOrWhiteSpace(usuario.Telefono) ? DBNull.Value : usuario.Telefono);
            cmd.Parameters.AddWithValue("@Estatus", usuario.Estatus);

            if (cambiarPass)
            {
                string nuevoHash = BCrypt.Net.BCrypt.HashPassword(nuevaPasswordPlano!, workFactor: 12);
                cmd.Parameters.AddWithValue("@Password", nuevoHash);
            }

            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CambiarEstatusUsuario(int idUsuario, string nuevoEstatus)
        {
            const string query = "UPDATE Usuarios SET ESTATUS = @Estatus WHERE idUsuario = @IdUsuario;";
            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Estatus", nuevoEstatus);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool TieneHistorialOperativo(int idUsuario)
        {
            const string query = @"
                SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM Ventas WHERE idUsuario = @IdUsuario)
                      OR EXISTS (SELECT 1 FROM MovimientosInventario WHERE IdUsuario = @IdUsuario)
                      OR EXISTS (SELECT 1 FROM OrdenesCompra WHERE IdUsuario = @IdUsuario)
                    THEN 1
                    ELSE 0
                END;";

            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public bool EliminarUsuarioFisico(int idUsuario)
        {
            const string query = "DELETE FROM Usuarios WHERE idUsuario = @IdUsuario;";
            using SqlConnection conn = ConexionBD.CrearConexion();
            using SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
