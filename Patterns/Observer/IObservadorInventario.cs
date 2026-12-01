namespace SIGERE.Patterns.Observer
{
    /// <summary>
    /// Interfaz Observer para las vistas que reaccionan a cambios de inventario.
    /// </summary>
    public interface IObservadorInventario
    {
        void AlActualizarInventario(EventoInventario evento);
    }
}
