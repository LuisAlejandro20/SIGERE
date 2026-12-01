using System;

namespace SIGERE.Patterns.Observer
{
    public class EventoInventario
    {
        public string TipoMovimiento { get; set; } = string.Empty;
        public string FolioReferencia { get; set; } = string.Empty;
        public int CantidadItemsAfectados { get; set; }
        public DateTime FechaHora { get; set; } = DateTime.Now;
        public string UsuarioResponsable { get; set; } = string.Empty;
    }
}
