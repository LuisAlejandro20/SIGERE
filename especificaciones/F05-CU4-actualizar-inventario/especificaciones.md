# F05 – CU4: Actualizar inventario (Recepción de mercancía)

**Responsable:** Sebastian Nuño Melendrez (22330482)  
**Prioridad:** Alta | **Puntos:** 2 | **Patrón GoF:** Observer (`InventarioSubject` / `EventoInventario`)

## Caso de uso
- **Actor principal:** Gerente.
- **Precondición:** El usuario inició sesión con rol `Gerente` y existen refacciones activas en el catálogo.
- **Postcondición:** Las existencias de las refacciones del lote se incrementan en `Productos`, se registran los movimientos en `MovimientosInventario` con el folio de referencia y se notifica a todos los observadores de inventario.

## Escenario principal
1. El gerente abre el módulo **Recepción de Mercancía** (`FrmRecepcionMercancia`).
2. Selecciona el tipo de movimiento (`Entrada por Compra`, `Devolución de Cliente` o `Ajuste Positivo de Inventario`) y captura el folio o número de factura.
3. Selecciona una refacción del catálogo, indica la cantidad recibida (>= 1) y pulsa **Agregar al Lote**.
4. El sistema agrega la partida al lote (o suma la cantidad si la refacción ya estaba en la lista) mostrando `StockAnterior` y `StockResultante`.
5. El gerente pulsa **Confirmar Recepción**.
6. `RecepcionInventarioController` valida folio y sesión, ejecuta la actualización transaccional en `InventarioDAO` y notifica a `InventarioSubject`.
7. El sistema confirma el éxito, limpia el lote y el folio, y actualiza automáticamente las vistas suscritas.

## Escenarios alternos
- **5a. Lote vacío:** No se han agregado refacciones. El sistema muestra `"Agrega al menos una refacción al lote antes de confirmar."` y cancela la operación.
- **5b. Folio vacío:** El campo folio está vacío o solo contiene espacios. El controlador retorna `false` con `"Debes ingresar un número de folio o factura de referencia."`.
- **6a. Error en base de datos o cantidad inválida:** Si algún producto no existe o tiene `CantidadRecibida <= 0`, `InventarioDAO` ejecuta `Rollback()` y retorna el error sin alterar existencias ni notificar a los observadores.

## Reglas de negocio
- Solo los usuarios con rol `Gerente` tienen acceso habilitado al módulo desde el menú principal.
- Cada entrada de mercancía debe quedar respaldada por un folio o factura y el ID del usuario responsable en `MovimientosInventario`.
- La notificación del patrón Observer solo se dispara si la transacción SQL concluye con `Commit()`.

## Criterios de aceptación (Given-When-Then)
```text
PT-16  Dado un Gerente autenticado, folio "FAC-2026-01" y un lote con 2 refacciones (cantidades > 0)
       Cuando pulsa "Confirmar Recepción"
       Entonces se incrementan las existencias en Productos, se registran en MovimientosInventario y se limpia el lote

PT-17  Dado FrmConsultaDisponibilidad y FrmPuntoVenta abiertas junto con FrmRecepcionMercancia
       Cuando el Gerente confirma un lote de recepción
       Entonces InventarioSubject notifica a todas las vistas suscritas y actualizan sus existencias automáticamente

PT-18  Dado un lote con 1 refacción pero el campo Folio vacío
       Cuando el Gerente pulsa "Confirmar Recepción"
       Entonces el sistema muestra "Debes ingresar un número de folio o factura de referencia." y no actualiza BD

PT-19  Dado un lote sin refacciones agregadas
       Cuando el Gerente pulsa "Confirmar Recepción"
       Entonces el sistema muestra "Agrega al menos una refacción al lote antes de confirmar." y no ejecuta consultas

PT-20  Dado una refacción agregada al lote con cantidad 5
       Cuando el Gerente vuelve a agregar la misma refacción con cantidad 3
       Entonces se acumula a 8 en la misma fila y StockResultante se recalcula correctamente
```

## Fuera de alcance
- Confirmación automática vinculada a una orden de compra de proveedor (programada en `F09 – CU8` para el Entregable 3).
