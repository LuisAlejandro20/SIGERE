namespace SIGERE.Models
{
    public class RefaccionStockCritico
    {
        public int IdProducto { get; set; }
        public string Clave { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int IdProveedor { get; set; }
        public string NombreProveedor { get; set; } = string.Empty;
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public int StockMaximo { get; set; }
        public decimal CostoCompra { get; set; }
        public int CantidadManual { get; set; }

        public int CantidadSugerida =>
            StockMaximo > StockActual ? StockMaximo - StockActual : (StockMinimo - StockActual) + 1;

        public decimal SubtotalEstimado => CantidadSugerida * CostoCompra;
    }
}
