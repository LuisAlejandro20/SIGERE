# F06 – CU5: Generar orden de compra (stock mínimo)

**Responsable:** Reyes Chávez Luis Alejandro  
**Prioridad:** Alta | **Puntos:** 3 | **Patrón GoF:** Factory Method (`OrdenCompraFactory`)

## Caso de uso
- **Actor principal:** Gerente.
- **Precondición:** El usuario inició sesión con rol `Gerente` y existen productos activos con `EXISTENCIA <= STOCK_MINIMO` asociados a un proveedor.
- **Postcondición:** Se generan y persisten una o más órdenes de compra (agrupadas automáticamente por proveedor) en `OrdenesCompra` y `DetalleOrdenCompra` con estado inicial `Pendiente`.

## Escenario principal
1. El gerente abre el módulo **Órdenes de Reabastecimiento** (`FrmOrdenesCompra`).
2. El sistema consulta y lista las refacciones en stock crítico (`EXISTENCIA <= STOCK_MINIMO`) junto con su proveedor, stock actual, mínimo, máximo, costo y cantidad sugerida, así como el historial de órdenes generadas.
3. El gerente marca las refacciones a solicitar y selecciona el modo de cálculo:
   - **Cálculo Automático:** completar hasta `StockMaximo`.
   - **Cantidad Manual:** usar el valor editado en la columna `CantidadManual`.
4. El gerente pulsa **Generar Órdenes por Proveedor**.
5. `OrdenCompraController` instancia la fábrica concreta (`OrdenAutomaticaStockMaximoFactory` o `OrdenManualPersonalizadaFactory`), agrupa las refacciones por `IdProveedor`, crea cada `OrdenCompra` con sus detalles y las guarda transaccionalmente en BD.
6. Opcionalmente, el gerente selecciona una orden del historial y actualiza su estado (`Enviada`, `Recibida` o `Cancelada`).

## Escenarios alternos
- **3a. Valor no numérico en `CantidadManual`:** El evento `DataError` del grid muestra `"Ingresa un número entero válido en 'CantidadManual'."` sin cerrar la aplicación.
- **4a. Ninguna refacción marcada:** El controlador lanza `ArgumentException` con `"Selecciona al menos una refacción para generar la orden."`.
- **4b. Sin sesión activa:** El controlador lanza `InvalidOperationException` con `"No hay una sesión de usuario activa."`.
- **6a. Estado inválido:** Si se intenta asignar un estado fuera de `{Pendiente, Enviada, Recibida, Cancelada}`, el controlador lanza `ArgumentException`.

## Reglas de negocio
- Todas las refacciones dentro de una misma orden deben pertenecer al mismo proveedor; si se seleccionan artículos de varios proveedores, el sistema genera una orden independiente por cada proveedor.
- En modo automático: si `StockMaximo > StockActual`, la cantidad es `StockMaximo - StockActual`; de lo contrario, `(StockMinimo - StockActual) + 1`.
- El total de la orden es siempre la suma de los subtotales de sus detalles (`CantidadSolicitada * CostoUnitario`).

## Criterios de aceptación (Given-When-Then)
```text
PT-21  Dado refacciones en stock crítico seleccionadas y modo "Cálculo Automático"
       Cuando el Gerente pulsa "Generar Órdenes por Proveedor"
       Entonces OrdenAutomaticaStockMaximoFactory calcula la cantidad hasta StockMaximo y guarda la orden con estado "Pendiente"

PT-22  Dado una refacción crítica con CantidadManual = 10 y modo "Cantidad Manual"
       Cuando el Gerente pulsa "Generar Órdenes por Proveedor"
       Entonces OrdenManualPersonalizadaFactory genera el detalle con exactamente 10 unidades y recalcula el total

PT-23  Dado 3 refacciones críticas pertenecientes a 2 proveedores distintos marcadas
       Cuando el Gerente genera las órdenes
       Entonces el sistema crea 2 órdenes independientes en OrdenesCompra, una para cada proveedor

PT-24  Dado ninguna refacción marcada en la tabla de alertas
       Cuando el Gerente pulsa "Generar Órdenes por Proveedor"
       Entonces el sistema muestra "Selecciona al menos una refacción para generar la orden." y no guarda nada en BD

PT-25  Dado una orden registrada en el historial con estado "Pendiente"
       Cuando el Gerente elige "Enviada" y pulsa "Actualizar Estado"
       Entonces la orden cambia a "Enviada" en BD y se refresca en el historial
```

## Fuera de alcance
- Confirmación de surtido vinculada a recepción con proveedor externo (programada en `F09 – CU8` para el Entregable 3).
