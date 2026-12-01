namespace SIGERE.Models
{
    public class Refaccion
    {
        public int IdRefaccion { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecioVenta { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string Ubicacion { get; set; } = string.Empty;

        public string EstadoStock
        {
            get
            {
                if (StockActual <= 0) return "Agotado";
                if (StockActual <= StockMinimo) return "Stock Bajo";
                return "Disponible";
            }
        }

        /// <summary>
        /// @inv StockActual >= 0 && StockMinimo >= 0 && PrecioVenta >= 0
        /// </summary>
        public bool EsInvarianteValido() =>
            StockActual >= 0 && StockMinimo >= 0 && PrecioVenta >= 0 && !string.IsNullOrWhiteSpace(Codigo);
    }
}
