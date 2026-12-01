# Plan de diseño: F02 – CU1 Registrar venta

**Responsable:** Ortega Coronado César David

## Clases por capa (Arquitectura MVC)
| Capa | Clase / Interfaz | Ruta en repositorio | Responsabilidad |
|---|---|---|---|
| **Vista** | `FrmPuntoVenta` | `SIGERE/Views/FrmPuntoVenta.cs` | Captura búsqueda, carrito, tarifa y muestra totales. Implementa `IObservadorInventario` para refrescar catálogo ante cambios de stock. |
| **Controlador** | `VentaController` | `SIGERE/Controllers/VentaController.cs` | Coordina búsqueda de disponibles, delegación de estrategia de descuento, cálculo de totales y guardado de venta pendiente. |
| **Modelo** | `Venta`, `DetalleVenta`, `Refaccion`, `SesionUsuario` | `SIGERE/Models/` | Entidades de dominio con cálculo de `DetalleVenta.Subtotal` y control de sesión activa. |
| **Patrón GoF** | `IEstrategiaDescuento`, `DescuentoPublicoGeneral`, `DescuentoTallerTecnico`, `DescuentoMayoreo` | `SIGERE/Patterns/Strategy/IEstrategiaDescuento.cs` | Encapsula las reglas intercambiables de cálculo de descuentos en tiempo de ejecución. |
| **Acceso a Datos** | `IVentaDAO`, `VentaDAO`, `IInventarioDAO`, `InventarioDAO` | `SIGERE/Database/` | Persistencia transaccional de `Ventas` y `DetalleVentas` y consulta de catálogo. |

## Patrón GoF aplicado: Strategy (Comportamiento)
- **Problema:** Calcular descuentos por tipo de cliente dentro de `VentaController` con múltiples `if/else` o `switch` acopla las reglas tarifarias al controlador y obliga a modificarlo cada vez que Electrónica Aranda agregue una promoción.
- **Solución:** Definir la interfaz `IEstrategiaDescuento` con `CalcularDescuento(decimal subtotal, int totalPiezas)` y delegar el cálculo desde `VentaController` a la estrategia inyectada por `EstablecerEstrategiaDescuento(...)`.
- **Relación con SOLID:** Cumple **Abierto/Cerrado (OCP)** al permitir nuevas tarifas creando una clase nueva sin modificar `VentaController`, y **Inversión de Dependencias (DIP)** al depender de `IVentaDAO`, `IInventarioDAO` e `IEstrategiaDescuento`.

## Diagrama UML (PlantUML)
```plantuml
@startuml
interface IEstrategiaDescuento {
  +Nombre : string
  +PorcentajeDescuento : decimal
  +CalcularDescuento(subtotal: decimal, totalPiezas: int) : decimal
}
class DescuentoPublicoGeneral
class DescuentoTallerTecnico
class DescuentoMayoreo
class VentaController {
  -_ventaDAO : IVentaDAO
  -_inventarioDAO : IInventarioDAO
  -_estrategiaDescuento : IEstrategiaDescuento
  +EstablecerEstrategiaDescuento(estrategia: IEstrategiaDescuento)
  +CalcularTotales(carrito: List<DetalleVenta>)
  +GuardarVentaPendiente(carrito: List<DetalleVenta>, out mensajeError: string) : int
}
IEstrategiaDescuento <|.. DescuentoPublicoGeneral
IEstrategiaDescuento <|.. DescuentoTallerTecnico
IEstrategiaDescuento <|.. DescuentoMayoreo
VentaController --> IEstrategiaDescuento
@enduml
```

## Contratos de métodos clave
- **`VentaController.GuardarVentaPendiente(List<DetalleVenta> carrito, out string mensajeError)`**
  - `@pre`: `carrito != null && carrito.Count > 0 && SesionUsuario.Instancia.HaySesionActiva == true`
  - `@post`: Retorna `idVenta > 0` con registro en `Ventas` (`ESTATUS = 'Pendiente'`) y sus filas en `DetalleVentas`; en fallo retorna `-1` y asigna `mensajeError`.
  - `@inv`: `Total == Subtotal - Descuento` y `Descuento >= 0`.
- **`IEstrategiaDescuento.CalcularDescuento(decimal subtotal, int totalPiezas)`**
  - `@pre`: `subtotal >= 0 && totalPiezas >= 0`
  - `@post`: Retorna `0 <= descuento <= subtotal`.
