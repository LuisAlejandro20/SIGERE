using System;

namespace SIGERE.Models
{
    /// <summary>
    /// Patrón Creacional: Singleton.
    /// Garantiza una única instancia de la sesión activa en toda la aplicación SIGERE.
    /// </summary>
    public sealed class SesionUsuario
    {
        private static SesionUsuario? _instancia;
        private static readonly object _bloqueo = new object();

        public Usuario? UsuarioActual { get; private set; }
        public bool HaySesionActiva => UsuarioActual != null;

        private SesionUsuario() { }

        public static SesionUsuario Instancia
        {
            get
            {
                lock (_bloqueo)
                {
                    return _instancia ??= new SesionUsuario();
                }
            }
        }

        /// <summary>
        /// @pre usuario != null && usuario.EsInvarianteValido() && usuario.Estatus == "Activo"
        /// @post HaySesionActiva == true && UsuarioActual == usuario
        /// </summary>
        public void IniciarSesion(Usuario usuario)
        {
            if (usuario == null || !usuario.EsInvarianteValido() || usuario.Estatus != "Activo")
                throw new InvalidOperationException("No se puede iniciar sesión con un usuario inválido o inactivo.");

            UsuarioActual = usuario;
        }

        /// <summary>
        /// @post HaySesionActiva == false && UsuarioActual == null
        /// </summary>
        public void CerrarSesion()
        {
            UsuarioActual = null;
        }

        public bool EsGerente() =>
            HaySesionActiva && string.Equals(UsuarioActual!.Rol, "Gerente", StringComparison.OrdinalIgnoreCase);
    }
}
