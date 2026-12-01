using System;
using SIGERE.Models;

namespace SIGERE.Patterns.Factory
{
    /// <summary>
    /// Patrón Creacional: Factory Method.
    /// Encapsula la construcción de cuentas de usuario con reglas y cifrado BCrypt según el rol.
    /// </summary>
    public abstract class UsuarioFactory
    {
        protected abstract string RolAsignado { get; }

        public Usuario CrearUsuario(string nombre, string nombreUsuario, string passwordPlano, string correo, string telefono)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre completo es obligatorio.");
            if (string.IsNullOrWhiteSpace(nombreUsuario) || nombreUsuario.Trim().Length < 4)
                throw new ArgumentException("El nombre de usuario debe tener al menos 4 caracteres.");
            if (string.IsNullOrWhiteSpace(passwordPlano) || passwordPlano.Length < 8)
                throw new ArgumentException("La contraseña debe tener al menos 8 caracteres.");
            if (!string.IsNullOrWhiteSpace(correo) && !correo.Contains("@"))
                throw new ArgumentException("El formato del correo electrónico no es válido.");

            string hashSeguro = BCrypt.Net.BCrypt.HashPassword(passwordPlano, workFactor: 12);

            var usuario = new Usuario
            {
                Nombre = nombre.Trim(),
                NombreUsuario = nombreUsuario.Trim().ToLowerInvariant(),
                Password = hashSeguro,
                Rol = RolAsignado,
                CorreoElectronico = correo?.Trim().ToLowerInvariant() ?? string.Empty,
                Telefono = telefono?.Trim() ?? string.Empty,
                Estatus = "Activo",
                FechaAlta = DateTime.Now
            };

            if (!usuario.EsInvarianteValido())
                throw new InvalidOperationException("El usuario creado no cumple con las invariantes del sistema.");

            return usuario;
        }
    }

    public class GerenteFactory : UsuarioFactory
    {
        protected override string RolAsignado => "Gerente";
    }

    public class VendedorFactory : UsuarioFactory
    {
        protected override string RolAsignado => "Vendedor";
    }
}
