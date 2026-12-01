using System;
using SIGERE.DataAccess;
using SIGERE.Models;

namespace SIGERE.Controllers
{
    public class UsuarioController
    {
        private readonly IUsuarioDAO _usuarioDAO;

        public UsuarioController(IUsuarioDAO? usuarioDAO = null)
        {
            _usuarioDAO = usuarioDAO ?? new UsuarioDAO();
        }

        public bool IniciarSesion(string usuario, string password, out string mensajeError)
        {
            mensajeError = string.Empty;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(password))
            {
                mensajeError = "Por favor ingresa tu usuario y contraseña.";
                return false;
            }

            try
            {
                Usuario? autenticado = _usuarioDAO.Autenticar(usuario, password);
                if (autenticado == null)
                {
                    mensajeError = "Usuario o contraseña incorrectos.";
                    return false;
                }

                SesionUsuario.Instancia.IniciarSesion(autenticado);
                return true;
            }
            catch (UnauthorizedAccessException ex)
            {
                mensajeError = ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                mensajeError = $"Error de conexión con la base de datos: {ex.Message}";
                return false;
            }
        }

        public bool RecuperarAcceso(string datoContacto, out string mensaje)
        {
            try
            {
                return _usuarioDAO.RecuperarAcceso(datoContacto, out mensaje);
            }
            catch (Exception ex)
            {
                mensaje = $"No se pudo procesar la recuperación: {ex.Message}";
                return false;
            }
        }

        public void CerrarSesion()
        {
            SesionUsuario.Instancia.CerrarSesion();
        }
    }
}
