# F02 – CU1: Registrar venta

**Responsable:** Ortega Coronado César David  
**Prioridad:** Alta | **Puntos:** 3 | **Patrón GoF:** Strategy (`IEstrategiaDescuento`)

## Caso de uso
- **Actor principal:** Vendedor (o Gerente en mostrador).
- **Precondición:** El usuario inició sesión en SIGERE (`SesionUsuario.Instancia.HaySesionActiva == true`) y existen refacciones activas con existencia mayor a 0 en la base de datos.
- **Postcondición:** La venta y su detalle quedan registrados en las tablas `Ventas` (estatus `Pendiente`) y `DetalleVentas` con un folio único `VTA-{idVenta}`, lista para su cobro en Caja.

## Escenario principal
1. El vendedor abre el módulo **Registro de Ventas** (`FrmPuntoVenta`).
2. El sistema carga el catálogo de refacciones disponibles (`StockActual > 0`).
3. El vendedor busca una refacción por clave o nombre, indica la cantidad y la agrega al carrito.
4. El sistema valida que la cantidad acumulada no supere `StockActual` y actualiza el carrito.
5. El vendedor selecciona la tarifa/descuento aplicable (`Público General 0%`, `Técnico / Taller 10%` o `Mayoreo 15% a partir de 5 pzas`).
6. El sistema calcula en tiempo real el subtotal, el descuento mediante la estrategia activa y el total.
7. El vendedor pulsa **Registrar y Enviar a Caja**.
8. El sistema guarda la venta en `Ventas` y `DetalleVentas` dentro de una transacción, muestra el folio `VTA-{idVenta}` y limpia el carrito.

## Escenarios alternos
- **3a. Stock insuficiente:** La cantidad solicitada (más la ya agregada al carrito) supera `StockActual`. El sistema muestra `"Stock insuficiente. Disponible: {StockActual}."` y no agrega el artículo.
- **5a. Mayoreo con menos de 5 piezas:** El vendedor elige `Mayoreo (15% a partir de 5 pzas)` pero el total de piezas del carrito es menor a 5. La estrategia devuelve `$0.00` de descuento.
- **7a. Carrito vacío:** El vendedor intenta guardar sin artículos en el carrito. El sistema muestra `"El carrito está vacío."` y no realiza inserciones en la base de datos.
- **7b. Sin sesión activa:** Si `SesionUsuario.Instancia.HaySesionActiva` es falso, el sistema muestra `"No hay sesión activa."` y cancela el registro.

## Reglas de negocio
- Solo se muestran para venta refacciones activas con `EXISTENCIA > 0`.
- Un artículo repetido en el carrito acumula su cantidad sin duplicar filas.
- El descuento depende dinámicamente del tipo de cliente seleccionado (`0%`, `10%`, o `15%` si `totalPiezas >= 5`).
- La venta se guarda inicialmente con `ESTATUS = 'Pendiente'` y `METODO_PAGO = 'Pendiente'`; el descuento de inventario ocurre al cobrarla (CU2).

## Criterios de aceptación (Given-When-Then)
```text
PT-01  Dado un vendedor con sesión activa y 2 refacciones con stock suficiente
       Cuando agrega ambas al carrito con tarifa "Público General (0%)" y pulsa "Registrar y Enviar a Caja"
       Entonces se guarda la venta en BD con estatus "Pendiente", descuento $0.00 y se muestra el folio "VTA-{id}"

PT-02  Dado un carrito con subtotal de $500.00
       Cuando el vendedor selecciona la tarifa "Técnico / Taller (10%)"
       Entonces DescuentoTallerTecnico calcula un descuento de $50.00 y muestra TOTAL: $450.00

PT-03  Dado un carrito con 5 piezas (subtotal $1,000.00) y luego un carrito con 4 piezas
       Cuando el vendedor selecciona "Mayoreo (15% a partir de 5 pzas)"
       Entonces aplica $150.00 de descuento con 5 piezas y $0.00 cuando solo hay 4 piezas

PT-04  Dado un carrito vacío
       Cuando el vendedor pulsa "Registrar y Enviar a Caja"
       Entonces el sistema muestra "El carrito está vacío." y no registra nada en la base de datos

PT-05  Dado una refacción con 3 unidades en existencia
       Cuando el vendedor intenta agregar 5 unidades al carrito
       Entonces el sistema muestra "Stock insuficiente. Disponible: 3." y no modifica el carrito
```

## Fuera de alcance
- Cobro de la venta, cálculo de cambio y descuento de inventario (especificados en `F03 – CU2`).
