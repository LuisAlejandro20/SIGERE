namespace SIGERE.Patterns.Strategy
{
    public class ResultadoPago
    {
        public bool Exitoso { get; set; }
        public decimal MontoCobrado { get; set; }
        public decimal Cambio { get; set; }
        public string Referencia { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
    }

    public interface IEstrategiaPago
    {
        string NombreMetodo { get; }
        ResultadoPago ProcesarPago(decimal totalPagar, decimal montoRecibido, string referencia);
    }

    public class PagoEfectivoStrategy : IEstrategiaPago
    {
        public string NombreMetodo => "Efectivo";

        public ResultadoPago ProcesarPago(decimal totalPagar, decimal montoRecibido, string referencia)
        {
            if (montoRecibido < totalPagar)
            {
                return new ResultadoPago
                {
                    Exitoso = false,
                    Mensaje = $"Monto insuficiente. Faltan {(totalPagar - montoRecibido):C2}."
                };
            }

            return new ResultadoPago
            {
                Exitoso = true,
                MontoCobrado = totalPagar,
                Cambio = montoRecibido - totalPagar,
                Referencia = "EFECTIVO",
                Mensaje = $"Pago en efectivo aprobado. Cambio: {(montoRecibido - totalPagar):C2}."
            };
        }
    }

    public class PagoTarjetaStrategy : IEstrategiaPago
    {
        public string NombreMetodo => "Tarjeta";

        public ResultadoPago ProcesarPago(decimal totalPagar, decimal montoRecibido, string referencia)
        {
            if (string.IsNullOrWhiteSpace(referencia) || referencia.Trim().Length < 4)
            {
                return new ResultadoPago
                {
                    Exitoso = false,
                    Mensaje = "Ingresa los últimos 4 dígitos o folio de autorización de la terminal."
                };
            }

            return new ResultadoPago
            {
                Exitoso = true,
                MontoCobrado = totalPagar,
                Cambio = 0m,
                Referencia = $"TARJ-{referencia.Trim()}",
                Mensaje = $"Pago con tarjeta aprobado (Ref: TARJ-{referencia.Trim()})."
            };
        }
    }

    public class PagoTransferenciaStrategy : IEstrategiaPago
    {
        public string NombreMetodo => "Transferencia";

        public ResultadoPago ProcesarPago(decimal totalPagar, decimal montoRecibido, string referencia)
        {
            if (string.IsNullOrWhiteSpace(referencia) || referencia.Trim().Length < 6)
            {
                return new ResultadoPago
                {
                    Exitoso = false,
                    Mensaje = "Ingresa el número de rastreo SPEI o referencia bancaria (mínimo 6 caracteres)."
                };
            }

            return new ResultadoPago
            {
                Exitoso = true,
                MontoCobrado = totalPagar,
                Cambio = 0m,
                Referencia = $"SPEI-{referencia.Trim()}",
                Mensaje = $"Transferencia validada (Ref: SPEI-{referencia.Trim()})."
            };
        }
    }
}
