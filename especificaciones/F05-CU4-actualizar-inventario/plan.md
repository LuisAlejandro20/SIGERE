# Plan de diseño: F05 – CU4 Actualizar inventario (Recepción de mercancía)

**Responsable:** Sebastian Nuño Melendrez (22330482)

## Clases por capa (Arquitectura MVC)
| Capa | Clase / Interfaz | Ruta en repositorio | Responsabilidad |
|---|---|---|---|
| **Vista** | `FrmRecepcionMercancia` | `SIGERE/Views/FrmRecepcionMercancia.cs` | Captura tipo de movimiento, folio, lote de refacciones y confirmación; también observa cambios para recargar su combo de catálogo. |
| **Controlador** | `RecepcionInventarioController` | `SIGERE/Controllers/RecepcionInventarioController.cs` | Valida precondiciones, delega el registro del lote a `IInventarioDAO` y publica `EventoInventario`. |
| **Modelo** | `ItemRecepcion`, `Refaccion`, `SesionUsuario` | `SIGERE/Models/` | Representa cada línea del lote con `StockResultante => StockAnterior + CantidadRecibida`. |
| **Patrón GoF** | `InventarioSubject`, `EventoInventario`, `IObservadorInventario` | `SIGERE/Patterns/Observer/` | Difunde el evento de recepción a las vistas suscritas de forma desacoplada. |
| **Acceso a Datos** | `IInventarioDAO`, `InventarioDAO` | `SIGERE/Database/` | Ejecuta `RegistrarLoteRecepcion` en una transacción SQL (`UPDATE Productos` + `INSERT MovimientosInventario`). |

## Patrón GoF aplicado: Observer (Comportamiento)
- **Problema:** Al ingresar mercancía nueva, tanto la consulta de disponibilidad como el punto de venta y el propio catálogo de recepción necesitan reflejar el nuevo stock sin que `RecepcionInventarioController` conozca referencias a formularios de Windows Forms.
- **Solución:** `RecepcionInventarioController` construye un `EventoInventario` (tipo, folio, cantidad de ítems, usuario) e invoca `InventarioSubject.Instancia.Notificar(evento)` solo tras un guardado exitoso.
- **Relación con SOLID:** Mantiene **Responsabilidad Única (SRP)** en el controlador y **Inversión de Dependencias (DIP)** mediante `IInventarioDAO` e `IObservadorInventario`.

## Diagrama UML (PlantUML)
```plantuml
@startuml
class RecepcionInventarioController {
  -_dao : IInventarioDAO
  +ObtenerCatalogo(filtro: string) : List<Refaccion>
  +ConfirmarRecepcion(items: List<ItemRecepcion>, tipoMovimiento: string, folio: string, out mensajeError: string) : bool
}
class InventarioSubject {
  +Instancia : InventarioSubject
  +Notificar(evento: EventoInventario)
}
class EventoInventario {
  +TipoMovimiento : string
  +FolioReferencia : string
  +CantidadItemsAfectados : int
  +UsuarioResponsable : string
}
interface IObservadorInventario {
  +AlActualizarInventario(evento: EventoInventario)
}
RecepcionInventarioController --> InventarioSubject : Notificar()
RecepcionInventarioController ..> EventoInventario
InventarioSubject o--> IObservadorInventario
@enduml
```

## Contratos de métodos clave
- **`RecepcionInventarioController.ConfirmarRecepcion(List<ItemRecepcion> items, string tipoMovimiento, string folio, out string mensajeError)`**
  - `@pre`: `!string.IsNullOrWhiteSpace(folio) && SesionUsuario.Instancia.HaySesionActiva && items != null && items.Count > 0 && items.All(i => i.CantidadRecibida > 0)`
  - `@post`: Si retorna `true`, cada refacción incrementó su `EXISTENCIA`, se insertó su registro en `MovimientosInventario` y se invocó `InventarioSubject.Instancia.Notificar(...)`.
  - `@inv`: `ItemRecepcion.StockResultante == StockAnterior + CantidadRecibida`.
