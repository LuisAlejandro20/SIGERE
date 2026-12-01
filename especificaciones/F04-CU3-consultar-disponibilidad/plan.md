# Plan de diseño: F04 – CU3 Consultar disponibilidad de productos

**Responsable:** Sebastian Nuño Melendrez (22330482)

## Clases por capa (Arquitectura MVC)
| Capa | Clase / Interfaz | Ruta en repositorio | Responsabilidad |
|---|---|---|---|
| **Vista** | `FrmConsultaDisponibilidad` | `SIGERE/Views/FrmConsultaDisponibilidad.cs` | Filtros, tabla con formato visual accesible, ficha de detalle y reacción a eventos Observer. |
| **Controlador** | `ConsultaInventarioController` | `SIGERE/Controllers/ConsultaInventarioController.cs` | Orquesta las búsquedas filtradas y carga de categorías delegando a `IInventarioDAO`. |
| **Modelo** | `Refaccion` | `SIGERE/Models/Refaccion.cs` | Encapsula datos de refacción, cálculo de `EstadoStock` e invariante `EsInvarianteValido()`. |
| **Patrón GoF** | `IObservadorInventario`, `InventarioSubject`, `EventoInventario` | `SIGERE/Patterns/Observer/` | Permite notificar automáticamente a las vistas suscritas cuando cambia el inventario. |
| **Acceso a Datos** | `IInventarioDAO`, `InventarioDAO` | `SIGERE/Database/` | Ejecuta consultas SQL parametrizadas `BuscarRefacciones` y `ObtenerCategorias`. |

## Patrón GoF aplicado: Observer (Comportamiento)
- **Problema:** Cuando se registran ventas (CU2) o recepciones de mercancía (CU4), la pantalla de consulta de disponibilidad mostraba existencias desactualizadas a menos que el usuario recargara manualmente o se acoplaran directamente los formularios entre sí.
- **Solución:** Implementar `InventarioSubject` (Singleton) que mantiene la lista de `IObservadorInventario`. `FrmConsultaDisponibilidad` se suscribe en su constructor, actualiza sus datos en `AlActualizarInventario(EventoInventario)` usando `BeginInvoke` si es necesario, y se desuscribe al cerrarse.
- **Relación con SOLID:** Refuerza **Abierto/Cerrado (OCP)** y bajo acoplamiento: los emisores (`CajaController`, `RecepcionInventarioController`) notifican sin conocer qué vistas están abiertas.

## Diagrama UML (PlantUML)
```plantuml
@startuml
interface IObservadorInventario {
  +AlActualizarInventario(evento: EventoInventario)
}
class InventarioSubject {
  -_instancia : InventarioSubject
  -_observadores : List<IObservadorInventario>
  +Instancia : InventarioSubject
  +Suscribir(obs: IObservadorInventario)
  +Desuscribir(obs: IObservadorInventario)
  +Notificar(evento: EventoInventario)
}
class FrmConsultaDisponibilidad {
  -_controller : ConsultaInventarioController
  +AlActualizarInventario(evento: EventoInventario)
}
class ConsultaInventarioController {
  -_dao : IInventarioDAO
  +Consultar(texto: string, categoria: string, estado: string) : List<Refaccion>
  +ObtenerCategorias() : List<string>
}
IObservadorInventario <|.. FrmConsultaDisponibilidad
InventarioSubject o--> IObservadorInventario
FrmConsultaDisponibilidad --> ConsultaInventarioController
@enduml
```

## Contratos de métodos clave
- **`ConsultaInventarioController.Consultar(string texto, string categoria, string estado)`**
  - `@pre`: Conexión a `SIGERE_DB` disponible.
  - `@post`: Retorna una lista (posiblemente vacía, nunca `null`) de `Refaccion` activas que cumplen los filtros indicados.
- **`Refaccion.EsInvarianteValido()`**
  - `@inv`: `StockActual >= 0 && StockMinimo >= 0 && PrecioVenta >= 0 && !string.IsNullOrWhiteSpace(Codigo)`.
