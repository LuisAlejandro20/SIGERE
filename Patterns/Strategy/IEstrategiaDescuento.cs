namespace SIGERE.Patterns.Strategy
{
    public interface IEstrategiaDescuento
    {
        string Nombre { get; }
        decimal PorcentajeDescuento { get; }
        decimal CalcularDescuento(decimal subtotal, int totalPiezas);
    }

    public class DescuentoPublicoGeneral : IEstrategiaDescuento
    {
        public string Nombre => "Público General (0%)";
        public decimal PorcentajeDescuento => 0m;
        public decimal CalcularDescuento(decimal subtotal, int totalPiezas) => 0m;
    }

    public class DescuentoTallerTecnico : IEstrategiaDescuento
    {
        public string Nombre => "Técnico / Taller (10%)";
        public decimal PorcentajeDescuento => 0.10m;
        public decimal CalcularDescuento(decimal subtotal, int totalPiezas) => subtotal * PorcentajeDescuento;
    }

    public class DescuentoMayoreo : IEstrategiaDescuento
    {
        public string Nombre => "Mayoreo (15% a partir de 5 pzas)";
        public decimal PorcentajeDescuento => 0.15m;
        public decimal CalcularDescuento(decimal subtotal, int totalPiezas) =>
            totalPiezas >= 5 ? subtotal * PorcentajeDescuento : 0m;
    }
}
