# F03 – CU2: Cobrar venta

**Responsable:** Ortega Coronado César David  
**Prioridad:** Alta | **Puntos:** 3 | **Patrón GoF:** Strategy (`IEstrategiaPago`)

## Caso de uso
- **Actor principal:** Vendedor / Cajero (o Gerente).
- **Precondición:** El usuario inició sesión y existe al menos una venta en estado `Pendiente` registrada en el sistema.
- **Postcondición:** La venta cambia a estatus `Pagada` con su método y referencia de pago, se descuenta el inventario de cada refacción, se registra la salida en `MovimientosInventario`, se notifica a los observadores de inventario y se genera el comprobante de venta.

## Escenario principal
1. El usuario abre el módulo **Caja y Comprobantes** (`FrmCajaCobro`).
2. El sistema lista las ventas con estatus `Pendiente` y muestra la vista previa del ticket al seleccionar una venta.
3. El usuario elige el método de pago (`Efectivo`, `Tarjeta` o `Transferencia`).
4. El usuario captura el efectivo recibido (si es Efectivo) o la referencia/folio bancario (si es Tarjeta o Transferencia).
5. El usuario pulsa **Confirmar Cobro y Emitir Comprobante**.
6. El sistema ejecuta la estrategia de pago seleccionada, valida el cobro y confirma la transacción en BD descontando existencias.
7. El sistema notifica a `InventarioSubject` (`"Salida por Venta"`), muestra el comprobante final con cambio/referencia y actualiza la lista de ventas pendientes.

## Escenarios alternos
- **4a. Efectivo insuficiente:** `montoRecibido < totalPagar`. `PagoEfectivoStrategy` rechaza el cobro y muestra `"Monto insuficiente. Faltan {diferencia}."`.
- **4b. Referencia de tarjeta inválida:** La referencia está vacía o tiene menos de 4 caracteres. `PagoTarjetaStrategy` muestra `"Ingresa los últimos 4 dígitos o folio de autorización de la terminal."`.
- **4c. Referencia de transferencia inválida:** La referencia está vacía o tiene menos de 6 caracteres. `PagoTransferenciaStrategy` muestra `"Ingresa el número de rastreo SPEI o referencia bancaria (mínimo 6 caracteres)."`.
- **6a. Venta ya cobrada o stock insuficiente en BD:** Si otra terminal cobró la venta o la existencia en `Productos` ya no cubre la cantidad, `VentaDAO` ejecuta `Rollback()` y muestra el mensaje de error sin modificar datos.

## Reglas de negocio
- Solo las ventas con estatus `Pendiente` pueden cobrarse.
- El cobro, el descuento de `Productos.EXISTENCIA` y el registro en `MovimientosInventario` son atómicos (todo o nada).
- Cada método de pago aplica su propia regla de validación y formato de referencia (`EFECTIVO`, `TARJ-{ref}`, `SPEI-{ref}`).

## Criterios de aceptación (Given-When-Then)
```text
PT-06  Dado una venta pendiente de $200.00 con stock disponible
       Cuando el cajero selecciona "Efectivo", ingresa $500.00 y confirma el cobro
       Entonces se aprueba con cambio de $300.00, cambia a "Pagada", descuenta stock y muestra el comprobante

PT-07  Dado una venta pendiente de $200.00
       Cuando el cajero selecciona "Efectivo" e ingresa $150.00
       Entonces el sistema muestra "Monto insuficiente. Faltan $50.00." y no altera la venta ni el stock

PT-08  Dado una venta pendiente seleccionada
       Cuando el cajero selecciona "Tarjeta" con referencia "4821"
       Entonces se aprueba con referencia "TARJ-4821" y cambio $0.00 (y rechaza si tiene menos de 4 caracteres)

PT-09  Dado una venta pendiente seleccionada
       Cuando el cajero selecciona "Transferencia" con referencia "987654"
       Entonces se aprueba con referencia "SPEI-987654" y cambio $0.00 (y rechaza si tiene menos de 6 caracteres)

PT-10  Dado una venta cuyos artículos ya no tienen existencia suficiente en BD
       Cuando el cajero intenta confirmar el cobro
       Entonces la transacción hace rollback, muestra "Stock insuficiente para la refacción..." y la venta sigue "Pendiente"
```

## Fuera de alcance
- Reportes consolidados de corte de caja y ventas históricas (programados para `F08 – CU6` en el Entregable 3).
