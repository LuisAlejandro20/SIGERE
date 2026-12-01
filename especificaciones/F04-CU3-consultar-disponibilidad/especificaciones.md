# F04 – CU3: Consultar disponibilidad de productos

**Responsable:** Sebastian Nuño Melendrez (22330482)  
**Prioridad:** Alta | **Puntos:** 1 | **Patrón GoF:** Observer (`IObservadorInventario` / `InventarioSubject`)

## Caso de uso
- **Actor principal:** Vendedor / Gerente.
- **Precondición:** El usuario inició sesión en SIGERE y existen refacciones registradas en la tabla `Productos`.
- **Postcondición:** El usuario visualiza en tiempo real el listado de refacciones filtradas, su ubicación física, precio, stock actual, stock mínimo y estado (`Disponible`, `Stock Bajo`, `Agotado`).

## Escenario principal
1. El usuario abre el módulo **Consulta de Disponibilidad** (`FrmConsultaDisponibilidad`).
2. La vista se suscribe a `InventarioSubject.Instancia`, carga las categorías disponibles y consulta el inventario activo.
3. El usuario ingresa opcionalmente un texto de búsqueda (clave o nombre), selecciona una categoría y/o un estado de stock, y pulsa **Filtrar**.
4. El sistema consulta `ConsultaInventarioController.Consultar(...)` y despliega los resultados en la tabla, resaltando `Stock Bajo` y `Agotado` con texto y color.
5. Al seleccionar una fila, el sistema muestra la ficha detallada con código, nombre, ubicación, precio de venta, existencia y nivel mínimo.
6. Si ocurre una venta o recepción en otro módulo, `AlActualizarInventario` recarga automáticamente la tabla y muestra el folio del movimiento.

## Escenarios alternos
- **3a. Búsqueda sin coincidencias:** Ninguna refacción cumple los filtros. La tabla queda vacía y el resumen muestra `"Resultados: 0 | Stock Bajo: 0 | Agotados: 0"`.
- **6a. Ventana cerrada:** Al cerrar `FrmConsultaDisponibilidad`, `OnFormClosed` ejecuta `InventarioSubject.Instancia.Desuscribir(this)` para evitar notificaciones a formularios desechados.

## Reglas de negocio
- Solo se muestran refacciones con `ESTATUS = 'Activo'`.
- El estado de stock se determina en el modelo `Refaccion`: `StockActual <= 0` → `Agotado`; `StockActual <= StockMinimo` → `Stock Bajo`; en otro caso → `Disponible`.
- La información de estado nunca se comunica solo con color; siempre incluye la etiqueta textual del estado (WCAG 1.4.1).

## Criterios de aceptación (Given-When-Then)
```text
PT-11  Dado refacciones activas registradas en la base de datos
       Cuando el usuario escribe parte del nombre o clave y pulsa "Filtrar"
       Entonces el sistema muestra solo las coincidencias ordenadas alfabéticamente y actualiza la ficha al seleccionar una fila

PT-12  Dado refacciones en estado "Disponible", "Stock Bajo" y "Agotado"
       Cuando el usuario selecciona el filtro Estado = "Stock Bajo" y pulsa "Filtrar"
       Entonces se muestran únicamente las refacciones con existencia menor o igual al stock mínimo

PT-13  Dado FrmConsultaDisponibilidad abierta y suscrita a InventarioSubject
       Cuando se confirma una recepción de mercancía o un cobro de venta
       Entonces AlActualizarInventario refresca automáticamente la tabla y muestra el folio en lblNotificacion

PT-14  Dado FrmConsultaDisponibilidad abierta
       Cuando el usuario cierra la ventana
       Entonces OnFormClosed desuscribe la vista de InventarioSubject sin generar errores en notificaciones posteriores

PT-15  Dado un texto de búsqueda inexistente "NO-EXISTE-999"
       Cuando el usuario ejecuta la consulta
       Entonces la tabla aparece vacía y lblResumen indica "Resultados: 0 | Stock Bajo: 0 | Agotados: 0"
```

## Fuera de alcance
- Modificación directa de existencias o alta de nuevos productos (las entradas se realizan en `F05 – CU4`).
