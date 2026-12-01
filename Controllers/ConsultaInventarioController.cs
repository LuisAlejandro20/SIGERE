using System.Collections.Generic;
using SIGERE.DataAccess;
using SIGERE.Models;

namespace SIGERE.Controllers
{
    public class ConsultaInventarioController
    {
        private readonly IInventarioDAO _dao;

        public ConsultaInventarioController(IInventarioDAO? dao = null)
        {
            _dao = dao ?? new InventarioDAO();
        }

        public List<Refaccion> Consultar(string texto, string categoria, string estado) =>
            _dao.BuscarRefacciones(texto, categoria, estado);

        public List<string> ObtenerCategorias() =>
            _dao.ObtenerCategorias();
    }
}
