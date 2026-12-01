using System.Collections.Generic;

namespace SIGERE.Patterns.Observer
{
    /// <summary>
    /// Sujeto (Subject) centralizado del patrón Observer para eventos de inventario.
    /// </summary>
    public sealed class InventarioSubject
    {
        private static InventarioSubject? _instancia;
        private static readonly object _bloqueo = new object();
        private readonly List<IObservadorInventario> _observadores = new List<IObservadorInventario>();

        private InventarioSubject() { }

        public static InventarioSubject Instancia
        {
            get
            {
                lock (_bloqueo)
                {
                    return _instancia ??= new InventarioSubject();
                }
            }
        }

        public void Suscribir(IObservadorInventario observador)
        {
            if (observador != null && !_observadores.Contains(observador))
                _observadores.Add(observador);
        }

        public void Desuscribir(IObservadorInventario observador)
        {
            if (observador != null)
                _observadores.Remove(observador);
        }

        public void Notificar(EventoInventario evento)
        {
            foreach (var obs in _observadores.ToArray())
            {
                obs.AlActualizarInventario(evento);
            }
        }
    }
}
