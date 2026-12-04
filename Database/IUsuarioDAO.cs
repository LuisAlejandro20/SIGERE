using System.Collections.Generic;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public interface IUsuarioDAO
    {
        Usuario? Autenticar(string nombreUsuario, string passwordIngresada);
        bool RecuperarAcceso(string datoContacto, out string mensajeResultado);
        List<Usuario> ObtenerTodos();
        int CrearUsuario(Usuario usuario);
        bool ActualizarUsuario(Usuario usuario, string? nuevaPasswordPlano);
        bool CambiarEstatusUsuario(int idUsuario, string nuevoEstatus);
        bool TieneHistorialOperativo(int idUsuario);
        bool EliminarUsuarioFisico(int idUsuario);
    }
}
