using System.Collections.Generic;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public interface IInventarioDAO
    {
        List<Refaccion> BuscarRefacciones(string filtroTexto, string categoria, string estadoStock);
        List<string> ObtenerCategorias();
        bool RegistrarLoteRecepcion(List<ItemRecepcion> items, string tipoMovimiento, string folio, int idUsuario, out string mensajeError);
    }
}
