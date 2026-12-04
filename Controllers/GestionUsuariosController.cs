using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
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

            try
            {
                return _dao.CrearUsuario(nuevo);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException($"El nombre de usuario '{nuevo.NombreUsuario}' ya está registrado.");
            }
        }

        public bool EditarUsuario(int idUsuario, string nombre, string nombreUsuario, string rol, string correo, string telefono, string estatus, string? nuevaPassword)
        {
            if (idUsuario <= 0)
                throw new ArgumentException("Selecciona un usuario válido para editar.");
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(nombreUsuario) || nombreUsuario.Trim().Length < 4)
                throw new ArgumentException("El nombre es obligatorio y el usuario debe tener al menos 4 caracteres.");
            if (!string.IsNullOrWhiteSpace(correo) && !correo.Contains("@"))
                throw new ArgumentException("El formato del correo electrónico no es válido.");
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

            if (!usuarioEditado.EsInvarianteValido())
                throw new ArgumentException("El rol o el estatus seleccionado no son válidos.");

            try
            {
                return _dao.ActualizarUsuario(usuarioEditado, nuevaPassword);
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException($"El nombre de usuario '{usuarioEditado.NombreUsuario}' ya pertenece a otra cuenta.");
            }
        }

        public bool EliminarUsuario(int idUsuarioObjetivo)
        {
            return EliminarUsuario(idUsuarioObjetivo, out _);
        }

        public bool EliminarUsuario(int idUsuarioObjetivo, out bool fueBajaLogica)
        {
            fueBajaLogica = false;

            if (idUsuarioObjetivo <= 0)
                throw new ArgumentOutOfRangeException(nameof(idUsuarioObjetivo));

            if (SesionUsuario.Instancia.HaySesionActiva &&
                SesionUsuario.Instancia.UsuarioActual!.IdUsuario == idUsuarioObjetivo)
            {
                throw new InvalidOperationException("No puedes eliminar tu propio usuario en sesión.");
            }

            if (_dao.TieneHistorialOperativo(idUsuarioObjetivo))
            {
                fueBajaLogica = true;
                return _dao.CambiarEstatusUsuario(idUsuarioObjetivo, "Inactivo");
            }

            try
            {
                return _dao.EliminarUsuarioFisico(idUsuarioObjetivo);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                fueBajaLogica = true;
                return _dao.CambiarEstatusUsuario(idUsuarioObjetivo, "Inactivo");
            }
        }
    }
}
