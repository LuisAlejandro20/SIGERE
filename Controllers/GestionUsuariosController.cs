using System;
using System.Collections.Generic;
using SIGERE.DataAccess;
using SIGERE.Models;
using SIGERE.Patterns.Factory;

namespace SIGERE.Controllers
{
    public class GestionUsuariosController
    {
        private readonly IUsuarioDAO _dao;

        public GestionUsuariosController(IUsuarioDAO? dao = null)
        {
            _dao = dao ?? new UsuarioDAO();
        }

        public List<Usuario> ListarUsuarios() => _dao.ObtenerTodos();

        public int RegistrarUsuario(string nombre, string nombreUsuario, string password, string rol, string correo, string telefono)
        {
            UsuarioFactory factory = rol == "Gerente"
                ? new GerenteFactory()
                : new VendedorFactory();

            Usuario nuevo = factory.CrearUsuario(nombre, nombreUsuario, password, correo, telefono);
            return _dao.CrearUsuario(nuevo);
        }

        public bool EditarUsuario(int idUsuario, string nombre, string nombreUsuario, string rol, string correo, string telefono, string estatus, string? nuevaPassword)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("Selecciona un usuario válido para editar.");
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException("El nombre y el nombre de usuario son obligatorios.");
            if (!string.IsNullOrWhiteSpace(nuevaPassword) && nuevaPassword.Length < 8)
                throw new ArgumentException("La nueva contraseña debe tener al menos 8 caracteres.");

            if (SesionUsuario.Instancia.HaySesionActiva &&
                SesionUsuario.Instancia.UsuarioActual!.IdUsuario == idUsuario &&
                estatus == "Inactivo")
            {
                throw new InvalidOperationException("No puedes desactivar tu propia cuenta mientras tienes la sesión abierta.");
            }

            var usuarioEditado = new Usuario
            {
                IdUsuario = idUsuario,
                Nombre = nombre.Trim(),
                NombreUsuario = nombreUsuario.Trim().ToLowerInvariant(),
                Rol = rol,
                CorreoElectronico = correo?.Trim().ToLowerInvariant() ?? string.Empty,
                Telefono = telefono?.Trim() ?? string.Empty,
                Estatus = estatus
            };

            return _dao.ActualizarUsuario(usuarioEditado, nuevaPassword);
        }

        public bool EliminarUsuario(int idUsuarioObjetivo)
        {
            if (idUsuarioObjetivo <= 0)
                throw new ArgumentOutOfRangeException(nameof(idUsuarioObjetivo));

            if (SesionUsuario.Instancia.HaySesionActiva &&
                SesionUsuario.Instancia.UsuarioActual!.IdUsuario == idUsuarioObjetivo)
            {
                throw new InvalidOperationException("No puedes eliminar tu propio usuario en sesión.");
            }

            try
            {
                return _dao.EliminarUsuarioFisico(idUsuarioObjetivo);
            }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                return _dao.CambiarEstatusUsuario(idUsuarioObjetivo, "Inactivo");
            }
        }
    }
}
