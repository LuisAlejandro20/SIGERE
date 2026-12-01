# Plan de diseño: F03 – CU2 Cobrar venta

**Responsable:** Ortega Coronado César David

## Clases por capa (Arquitectura MVC)
| Capa | Clase / Interfaz | Ruta en repositorio | Responsabilidad |
|---|---|---|---|
| **Vista** | `FrmCajaCobro` | `SIGERE/Views/FrmCajaCobro.cs` | Muestra ventas pendientes/pagadas, controles de cobro según método y vista previa del comprobante. |
| **Controlador** | `CajaController` | `SIGERE/Controllers/CajaController.cs` | Delega la validación a `IEstrategiaPago`, invoca el cobro en BD, notifica a `InventarioSubject` y formatea el comprobante. |
| **Modelo** | `Venta`, `DetalleVenta`, `SesionUsuario` | `SIGERE/Models/` | Representa la venta, sus partidas y el cajero autenticado. |
| **Patrón GoF** | `IEstrategiaPago`, `ResultadoPago`, `PagoEfectivoStrategy`, `PagoTarjetaStrategy`, `PagoTransferenciaStrategy` | `SIGERE/Patterns/Strategy/IEstrategiaPago.cs` | Encapsula las reglas de validación y respuesta de cada método de pago. |
| **Acceso a Datos** | `IVentaDAO`, `VentaDAO` | `SIGERE/Database/` | Ejecuta `ConfirmarCobroYDescontarStock` dentro de una transacción SQL. |

## Patrón GoF aplicado: Strategy (Comportamiento)
- **Problema:** Cada método de pago (efectivo, tarjeta, transferencia) tiene validaciones, cálculo de cambio y formatos de referencia distintos. Concentrar esa lógica en `CajaController` produce condicionales rígidos difíciles de probar y extender.
- **Solución:** Definir `IEstrategiaPago` con `ProcesarPago(decimal totalPagar, decimal montoRecibido, string referencia)` devolviendo `ResultadoPago`. `CajaController` intercambia la estrategia en tiempo de ejecución mediante `EstablecerEstrategiaPago(...)`.
- **Relación con SOLID:** Refuerza **Abierto/Cerrado (OCP)** (agregar nuevos medios de pago sin modificar `CajaController`) y **Responsabilidad Única (SRP)** (cada estrategia valida solo su propio medio).

## Diagrama UML (PlantUML)
```plantuml
@startuml
interface IEstrategiaPago {
  +NombreMetodo : string
  +ProcesarPago(totalPagar: decimal, montoRecibido: decimal, referencia: string) : ResultadoPago
}
class PagoEfectivoStrategy
class PagoTarjetaStrategy
class PagoTransferenciaStrategy
class CajaController {
  -_ventaDAO : IVentaDAO
  -_estrategiaPago : IEstrategiaPago
  +EstablecerEstrategiaPago(estrategia: IEstrategiaPago)
  +ProcesarCobro(venta: Venta, montoRecibido: decimal, referencia: string) : ResultadoPago
  +GenerarTextoComprobante(...) : string
}
IEstrategiaPago <|.. PagoEfectivoStrategy
IEstrategiaPago <|.. PagoTarjetaStrategy
IEstrategiaPago <|.. PagoTransferenciaStrategy
CajaController --> IEstrategiaPago
@enduml
```

## Contratos de métodos clave
- **`CajaController.ProcesarCobro(Venta venta, decimal montoRecibido, string referencia)`**
  - `@pre`: `SesionUsuario.Instancia.HaySesionActiva == true && venta != null && venta.Estatus == "Pendiente"`
  - `@post`: Si `Exitoso == true`, la venta queda `Pagada` en BD, se descuenta `EXISTENCIA`, se inserta en `MovimientosInventario` y se notifica a `InventarioSubject`.
  - `@inv`: Ninguna refacción queda con `EXISTENCIA < 0` tras el cobro.
- **`PagoEfectivoStrategy.ProcesarPago(decimal totalPagar, decimal montoRecibido, string referencia)`**
  - `@pre`: `totalPagar >= 0 && montoRecibido >= 0`
  - `@post`: Si `montoRecibido >= totalPagar`, retorna `Exitoso == true` y `Cambio == montoRecibido - totalPagar`.
