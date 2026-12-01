using System.Collections.Generic;
using SIGERE.DataAccess;
using SIGERE.Models;
using SIGERE.Patterns.Observer;

namespace SIGERE.Controllers
{
    public class RecepcionInventarioController
    {
        private readonly IInventarioDAO _dao;

        public RecepcionInventarioController(IInventarioDAO? dao = null)
        {
            _dao = dao ?? new InventarioDAO();
        }

        public List<Refaccion> ObtenerCatalogo(string filtro = "") =>
            _dao.BuscarRefacciones(filtro, "Todas", "Todos");

        public bool ConfirmarRecepcion(List<ItemRecepcion> items, string tipoMovimiento, string folio, out string mensajeError)
        {
            if (string.IsNullOrWhiteSpace(folio))
            {
                mensajeError = "Debes ingresar un número de folio o factura de referencia.";
                return false;
            }

            if (!SesionUsuario.Instancia.HaySesionActiva)
            {
                mensajeError = "No hay una sesión de usuario activa.";
                return false;
            }

            var usuario = SesionUsuario.Instancia.UsuarioActual!;
            bool ok = _dao.RegistrarLoteRecepcion(items, tipoMovimiento, folio, usuario.IdUsuario, out mensajeError);

            if (ok)
            {
                InventarioSubject.Instancia.Notificar(new EventoInventario
                {
                    TipoMovimiento = tipoMovimiento,
                    FolioReferencia = folio.Trim(),
                    CantidadItemsAfectados = items.Count,
                    UsuarioResponsable = usuario.Nombre
                });
            }

            return ok;
        }
    }
}
