# Bitácora de Prompts y Auditoría Humana (SDD) – SIGERE (Equipo 5)

Registro de las tareas implementadas con apoyo de IA siguiendo Spec-Driven Development (SDD), documentando el contexto enviado, la auditoría humana y las correcciones aplicadas antes de integrar a la rama principal.

---

## Ficha 1 – F02 (CU1 Registrar venta): Patrón Strategy para descuentos
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F02 CU1 Registrar venta – Tarea T02 y T04: Patrón Strategy (`IEstrategiaDescuento`) y `VentaController` |
| **Archivos de contexto** | `constitution.md`, `F02-CU1-registrar-venta/especificaciones.md`, `F02-CU1-registrar-venta/plan.md` |
| **Prompt enviado** | *"Con base en `plan.md`, implementa `IEstrategiaDescuento` con estrategias Público General (0%), Técnico/Taller (10%) y Mayoreo (15% desde 5 piezas), e intégralo en `VentaController` respetando MVC, DIP (`IVentaDAO`, `IInventarioDAO`) y validaciones de carrito vacío y sesión activa."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA sugirió aplicar el 15% de mayoreo sin verificar el mínimo de 5 piezas y no acumulaba cantidades cuando se agregaba dos veces la misma refacción al carrito. **Corrección humana:** se añadió la condición `totalPiezas >= 5` en `DescuentoMayoreo` y la acumulación por `IdRefaccion` validando `totalSolicitado <= r.StockActual` en `FrmPuntoVenta`. |
| **Pruebas ejecutadas** | `PT-01`, `PT-02`, `PT-03`, `PT-04`, `PT-05`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(ventas): patrón Strategy de descuentos y registro de venta auditado` |
| **Responsable** | Ortega Coronado César David |

---

## Ficha 2 – F03 (CU2 Cobrar venta): Patrón Strategy para métodos de pago y transacción
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F03 CU2 Cobrar venta – Tarea T01, T02 y T03: `IEstrategiaPago`, `CajaController` y cobro transaccional |
| **Archivos de contexto** | `constitution.md`, `F03-CU2-cobrar-venta/especificaciones.md`, `F03-CU2-cobrar-venta/plan.md` |
| **Prompt enviado** | *"Implementa `IEstrategiaPago` (`PagoEfectivoStrategy`, `PagoTarjetaStrategy`, `PagoTransferenciaStrategy`) y `CajaController.ProcesarCobro` para cobrar ventas pendientes, descontar stock en transacción SQL y notificar a `InventarioSubject`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La versión inicial descontaba `EXISTENCIA` sin validar `EXISTENCIA >= @cantidad` en el `UPDATE` SQL y permitía recobrar una venta ya pagada. **Corrección humana:** se blindó `ConfirmarCobroYDescontarStock` con `WHERE idVenta = @idVenta AND ESTATUS = 'Pendiente'` y `WHERE IdProducto = @idProducto AND EXISTENCIA >= @cantidad` dentro de `SqlTransaction` con `Rollback()`. |
| **Pruebas ejecutadas** | `PT-06`, `PT-07`, `PT-08`, `PT-09`, `PT-10`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(caja): estrategias de pago y transacción segura de cobro` |
| **Responsable** | Ortega Coronado César David |

---

## Ficha 3 – F04 (CU3 Consultar disponibilidad): Patrón Observer en tiempo real
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F04 CU3 Consultar disponibilidad – Tarea T02 y T05: `InventarioSubject`, `IObservadorInventario` y `FrmConsultaDisponibilidad` |
| **Archivos de contexto** | `constitution.md`, `F04-CU3-consultar-disponibilidad/especificaciones.md`, `F04-CU3-consultar-disponibilidad/plan.md` |
| **Prompt enviado** | *"Implementa el patrón Observer (`InventarioSubject` thread-safe e `IObservadorInventario`) y suscribe `FrmConsultaDisponibilidad` para refrescar la tabla de existencias y mostrar la notificación del folio en tiempo real."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | El código generado no verificaba `IsDisposed` ni `InvokeRequired` en `AlActualizarInventario`, ni desuscribía el formulario al cerrarse. **Corrección humana:** se agregó validación `IsDisposed || !IsHandleCreated`, despacho seguro con `BeginInvoke` y `InventarioSubject.Instancia.Desuscribir(this)` en `OnFormClosed`, además de `AccessibleName` y atajos `&`. |
| **Pruebas ejecutadas** | `PT-11`, `PT-12`, `PT-13`, `PT-14`, `PT-15`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(inventario): consulta de disponibilidad con patrón Observer auditado` |
| **Responsable** | Sebastian Nuño Melendrez |

---

## Ficha 4 – F05 (CU4 Actualizar inventario): Recepción por lote y publicación Observer
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F05 CU4 Actualizar inventario – Tarea T02 y T03: `RegistrarLoteRecepcion` y `RecepcionInventarioController` |
| **Archivos de contexto** | `constitution.md`, `F05-CU4-actualizar-inventario/especificaciones.md`, `F05-CU4-actualizar-inventario/plan.md` |
| **Prompt enviado** | *"Implementa `RecepcionInventarioController.ConfirmarRecepcion` y `InventarioDAO.RegistrarLoteRecepcion` usando transacción SQL para sumar existencias, registrar `MovimientosInventario` y notificar a `InventarioSubject`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La propuesta inicial llamaba a `InventarioSubject.Instancia.Notificar` incluso si fallaba el guardado en BD y permitía folios en blanco. **Corrección humana:** se validó `string.IsNullOrWhiteSpace(folio)` y sesión activa antes de tocar BD, y se condicionó la notificación estrictamente a `if (ok)` tras `tx.Commit()`. |
| **Pruebas ejecutadas** | `PT-16`, `PT-17`, `PT-18`, `PT-19`, `PT-20`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(recepcion): actualización transaccional de inventario y eventos Observer` |
| **Responsable** | Sebastian Nuño Melendrez |

---

## Ficha 5 – F06 (CU5 Generar orden de compra): Patrón Factory Method
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F06 CU5 Generar orden de compra – Tarea T02 y T04: `OrdenCompraFactory` y `OrdenCompraController` |
| **Archivos de contexto** | `constitution.md`, `F06-CU5-generar-orden-compra/especificaciones.md`, `F06-CU5-generar-orden-compra/plan.md` |
| **Prompt enviado** | *"Con base en `plan.md`, implementa el patrón Factory Method con `OrdenCompraFactory`, `OrdenAutomaticaStockMaximoFactory` y `OrdenManualPersonalizadaFactory`, y agrupa las refacciones críticas por proveedor en `OrdenCompraController`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA no validaba que todas las refacciones de una orden pertenecieran al mismo proveedor ni manejaba errores de edición de celda en `DataGridView`. **Corrección humana:** se añadió validación `refacciones.Any(r => r.IdProveedor != idProveedor)`, lista blanca `EstadosValidos` en `CambiarEstadoOrden` y manejador `dgvCriticos.DataError`. |
| **Pruebas ejecutadas** | `PT-21`, `PT-22`, `PT-23`, `PT-24`, `PT-25`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(compras): Factory Method para órdenes de compra y agrupación por proveedor` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

## Ficha 6 – F07 (CU7 Gestionar usuarios): Patrón Factory Method con BCrypt
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F07 CU7 Gestionar usuarios – Tarea T02 y T04: `UsuarioFactory` y `GestionUsuariosController` |
| **Archivos de contexto** | `constitution.md`, `F07-CU7-gestionar-usuarios/especificaciones.md`, `F07-CU7-gestionar-usuarios/plan.md` |
| **Prompt enviado** | *"Implementa `UsuarioFactory` (`GerenteFactory`, `VendedorFactory`) con cifrado `BCrypt` (`workFactor: 12`) y `GestionUsuariosController` con CRUD completo evitando autoeliminación y manejando duplicados."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | El código generado mostraba la columna `Password` en el `DataGridView` y fallaba con excepción no controlada al eliminar usuarios con ventas históricas. **Corrección humana:** se ocultó la columna `Password`, se atrapó `SqlException` 2601/2627 para usuarios duplicados y `SqlException` 547 para aplicar baja lógica (`Inactivo`), además de bloquear autodesactivación/autoeliminación. |
| **Pruebas ejecutadas** | `PT-26`, `PT-27`, `PT-28`, `PT-29`, `PT-30`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(usuarios): Factory Method con BCrypt y manejo seguro de CRUD` |
| **Responsable** | Reyes Chávez Luis Alejandro |
