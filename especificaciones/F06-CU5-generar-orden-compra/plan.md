# Plan de diseño: F06 – CU5 Generar orden de compra

**Responsable:** Reyes Chávez Luis Alejandro

## Clases por capa (Arquitectura MVC)
| Capa | Clase / Interfaz | Ruta en repositorio | Responsabilidad |
|---|---|---|---|
| **Vista** | `FrmOrdenesCompra` | `SIGERE/Views/FrmOrdenesCompra.cs` | Presenta alertas de stock crítico, selección de modo automático/manual, historial y cambio de estado. |
| **Controlador** | `OrdenCompraController` | `SIGERE/Controllers/OrdenCompraController.cs` | Agrupa refacciones por proveedor, selecciona la fábrica concreta, persiste órdenes y valida cambios de estado. |
| **Modelo** | `OrdenCompra`, `DetalleOrdenCompra`, `RefaccionStockCritico` | `SIGERE/Models/` | Entidades de orden, detalle y alerta crítica con `CantidadSugerida`. |
| **Patrón GoF** | `OrdenCompraFactory`, `OrdenAutomaticaStockMaximoFactory`, `OrdenManualPersonalizadaFactory` | `SIGERE/Patterns/Factory/OrdenCompraFactory.cs` | Encapsula la creación validada de `OrdenCompra` delegando el cálculo de cantidad a las subclases. |
| **Acceso a Datos** | `IOrdenCompraDAO`, `OrdenCompraDAO` | `SIGERE/Database/` | Consulta alertas críticas y persiste `OrdenesCompra` + `DetalleOrdenCompra` en transacción SQL. |

## Patrón GoF aplicado: Factory Method (Creacional)
- **Problema:** Construir órdenes de compra con distintas políticas de reposición (automática a stock máximo vs. manual personalizada) duplicaría validaciones de proveedor, usuario, subtotales y totales en el controlador.
- **Solución:** Definir la clase abstracta `OrdenCompraFactory` cuyo método `CrearOrden(...)` centraliza validaciones y armado de `OrdenCompra`, delegando el método fábrica abstracto `CalcularCantidadSolicitada(RefaccionStockCritico)` a `OrdenAutomaticaStockMaximoFactory` y `OrdenManualPersonalizadaFactory`.
- **Relación con SOLID:** Refuerza **Inversión de Dependencias (DIP)** (el controlador trabaja con la abstracción `OrdenCompraFactory` e `IOrdenCompraDAO`) y **Abierto/Cerrado (OCP)** (nuevos criterios de pedido solo requieren una subclase nueva).

## Diagrama UML (PlantUML)
```plantuml
@startuml
abstract class OrdenCompraFactory {
  +{abstract} TipoOrden : string
  +CrearOrden(idProveedor: int, idUsuario: int, refacciones: List<RefaccionStockCritico>) : OrdenCompra
  #{abstract} CalcularCantidadSolicitada(item: RefaccionStockCritico) : int
}
class OrdenAutomaticaStockMaximoFactory {
  +TipoOrden : string
  #CalcularCantidadSolicitada(item: RefaccionStockCritico) : int
}
class OrdenManualPersonalizadaFactory {
  +TipoOrden : string
  #CalcularCantidadSolicitada(item: RefaccionStockCritico) : int
}
class OrdenCompraController {
  -_dao : IOrdenCompraDAO
  +GenerarOrdenes(seleccionadas: List<RefaccionStockCritico>, usarCalculoAutomatico: bool) : List<OrdenCompra>
  +CambiarEstadoOrden(idOrdenCompra: int, nuevoEstado: string) : bool
}
OrdenCompraFactory <|-- OrdenAutomaticaStockMaximoFactory
OrdenCompraFactory <|-- OrdenManualPersonalizadaFactory
OrdenCompraController ..> OrdenCompraFactory
@enduml
```

## Contratos de métodos clave
- **`OrdenCompraFactory.CrearOrden(int idProveedor, int idUsuario, List<RefaccionStockCritico> refacciones)`**
  - `@pre`: `idProveedor > 0 && idUsuario > 0 && refacciones != null && refacciones.Count > 0 && refacciones.All(r => r.IdProveedor == idProveedor)`
  - `@post`: Retorna una `OrdenCompra` con `Estado == "Pendiente"`, `Detalles.Count == refacciones.Count` y `Total == Detalles.Sum(d => d.Subtotal)`.
  - `@inv`: Cada detalle tiene `CantidadSolicitada > 0` y `Subtotal == CantidadSolicitada * CostoUnitario`.
- **`OrdenCompraController.CambiarEstadoOrden(int idOrdenCompra, string nuevoEstado)`**
  - `@pre`: `idOrdenCompra > 0 && EstadosValidos.Contains(nuevoEstado)`
  - `@post`: Actualiza `OrdenesCompra.Estado` en BD y retorna `true` si la orden existía.
