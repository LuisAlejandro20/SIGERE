namespace SIGERE.Models
{
    public class ItemRecepcion
    {
        public int IdRefaccion { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int StockAnterior { get; set; }
        public int CantidadRecibida { get; set; }
        public int StockResultante => StockAnterior + CantidadRecibida;
    }
}
