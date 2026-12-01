using System.Collections.Generic;
using SIGERE.Models;

namespace SIGERE.DataAccess
{
    public interface IOrdenCompraDAO
    {
        List<RefaccionStockCritico> ObtenerProductosEnStockCritico();
        int RegistrarOrdenConDetalles(OrdenCompra orden);
        List<OrdenCompra> ObtenerOrdenesRegistradas();
        bool ActualizarEstadoOrden(int idOrdenCompra, string nuevoEstado);
    }
}
