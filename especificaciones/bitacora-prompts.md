# Bitácora de Prompts y Auditoría Humana (SDD) – SIGERE (Equipo 5)

Registro detallado de las **30 tareas** desarrolladas con apoyo de IA bajo la metodología Spec-Driven Development (SDD). Cada ficha documenta el contexto proporcionado, el prompt enviado, las correcciones aplicadas tras la auditoría humana, las pruebas ejecutadas y el integrante responsable.

**Distribución equilibrada de auditoría:**
- **Ortega Coronado César David:** 10 fichas (2 de infraestructura/modelos + 8 de F02/CU1 y F03/CU2)
- **Sebastian Nuño Melendrez:** 10 fichas (2 de menú/accesibilidad + 8 de F04/CU3 y F05/CU4)
- **Reyes Chávez Luis Alejandro:** 10 fichas (2 de BD/permisos + 8 de F06/CU5 y F07/CU7)

---

## Bloque A: Infraestructura, Base de Datos, Menú Principal y Estándares Transversales

### Ficha 01 – Infraestructura BD: Centralización de conexión segura (`ConexionBD`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | Infraestructura BD – Tarea 1: Centralizar acceso a SQL Server sin credenciales en código |
| **Archivos de contexto** | `constitution.md` |
| **Prompt enviado** | *"Crea la clase estática `ConexionBD` en `SIGERE.DataAccess` usando `Microsoft.Data.SqlClient` que lea primero la variable de entorno `SIGERE_CONNECTION_STRING` y como respaldo `App.config` (`SIGERE_DB`), documentando `@pre` y `@post`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA incluía una cadena de conexión local hardcodeada como fallback si fallaba `App.config`. **Corrección humana:** se eliminó el fallback hardcodeado y se lanzó `InvalidOperationException` explícita si no existe la variable de entorno ni la clave `SIGERE_DB`. |
| **Pruebas ejecutadas** | Verificación de conexión desde `App.config` y prueba negativa sin cadena configurada: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): clase ConexionBD segura sin credenciales hardcodeadas` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 02 – Infraestructura Sesión: Patrón Singleton `SesionUsuario`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | Infraestructura Sesión – Tarea 2: Gestión de sesión activa thread-safe y contratos |
| **Archivos de contexto** | `constitution.md`, `SIGERE/Models/Usuario.cs` |
| **Prompt enviado** | *"Implementa `SesionUsuario` como Singleton thread-safe con `lock`, métodos `IniciarSesion(Usuario)`, `CerrarSesion()`, `EsGerente()` y contratos `@pre`/`@post` validando invariantes del usuario."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La propuesta inicial permitía iniciar sesión con cualquier objeto `Usuario` no nulo sin validar su estatus. **Corrección humana:** se agregó la precondición `usuario == null || !usuario.EsInvarianteValido() || usuario.Estatus != "Activo"` lanzando `InvalidOperationException`. |
| **Pruebas ejecutadas** | Prueba de instancia única, bloqueo a usuario inactivo y cierre de sesión: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(models): Singleton SesionUsuario con validacion de contratos` |
| **Responsable** | Ortega Coronado César David |

---

### Ficha 03 – Menú Principal: Diseño visual y estructura de `FrmMenuPrincipal`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | Menú Principal – Tarea 3: Construcción de panel de control y tarjetas de módulos |
| **Archivos de contexto** | `constitution.md` |
| **Prompt enviado** | *"Diseña `FrmMenuPrincipal` en Windows Forms con cabecera institucional de Electrónica Aranda, panel de usuario/rol activo, 6 botones de módulos con barra de color lateral (`CrearBotonModulo`) y botón de cierre de sesión."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | El diseño inicial usaba colores muy saturados y textos que se cortaban con nombres largos. **Corrección humana:** se ajustó la paleta institucional (`#0D1B40`, `#1F6FB2`, `#F1F5F9`), se añadió `AutoEllipsis = true` en `lblUsuarioActivo` y evento `Paint` personalizado para la franja de acento. |
| **Pruebas ejecutadas** | Revisión visual de resolución 860x580, contraste y navegación por teclado (`&1` a `&6`): Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(ui): diseno base de FrmMenuPrincipal y tarjetas de modulos` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 04 – Menú Principal: Control de permisos por rol y apertura única de ventanas
| Elemento | Detalle |
|---|---|
| **Función y tarea** | Menú Principal – Tarea 4: Restricción de módulos para Vendedor y ciclo de vida de formularios |
| **Archivos de contexto** | `constitution.md`, `SIGERE/Models/SesionUsuario.cs`, `SIGERE/Views/FrmMenuPrincipal.cs` |
| **Prompt enviado** | *"Implementa `ConfigurarSesionYPermisos()` para deshabilitar Recepción, Órdenes de Compra y Usuarios cuando el rol no sea Gerente, y un método genérico `AbrirFormularioUnico<T>()` que oculte el menú mientras se opera el módulo."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA abría las ventanas con `.Show()`, permitiendo abrir múltiples instancias repetidas del mismo módulo y dejando sesiones abiertas al cerrar con la X. **Corrección humana:** se cambió a `ShowDialog()` dentro de `using`, se añadió confirmación en `BtnCerrarSesion_Click` y limpieza en `OnFormClosed`. |
| **Pruebas ejecutadas** | Inicio de sesión como Vendedor (3 módulos bloqueados) y como Gerente (6 módulos activos): Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(ui): control de permisos por rol y navegacion modal en menu` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 05 – Estándar UI: Accesibilidad WCAG 2.2 y consistencia en vistas
| Elemento | Detalle |
|---|---|
| **Función y tarea** | Estándares UI – Tarea 5: Auditoría de etiquetas, atajos de teclado y contraste en formularios |
| **Archivos de contexto** | `constitution.md`, vistas en `SIGERE/Views/` |
| **Prompt enviado** | *"Revisa los formularios de SIGERE y agrega propiedades `AccessibleName`, mnemónicos con `&` en etiquetas/botones, botón `Regresar al Menú` consistente y mensajes de error en texto claro sin depender solo del color."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA solo añadió `ToolTip` y dejó `PlaceholderText` sin `Label` visible en algunos campos. **Corrección humana:** se mantuvieron etiquetas `Label` visibles sobre cada control (WCAG 3.3.2), `AcceptButton` para operar con Enter y contraste >= 4.5:1 en cabeceras y alertas. |
| **Pruebas ejecutadas** | Recorrido completo con teclado (`Tab`, `Alt + letra`, `Enter`) y verificación de contraste WebAIM: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `style(ui): accesibilidad WCAG 2.2 y consistencia visual en formularios` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 06 – Modelos Base: Invariantes en `Refaccion` y `Usuario`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | Modelos Base – Tarea 6: Definición de propiedades de dominio e invariantes `@inv` |
| **Archivos de contexto** | `constitution.md` |
| **Prompt enviado** | *"Crea las entidades `Refaccion` y `Usuario` en `SIGERE.Models` incluyendo `EstadoStock` calculado en `Refaccion` y el método `EsInvarianteValido()` documentado con `@inv` en ambas clases."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA usaba `double` para `PrecioVenta` y permitía `StockActual < 0`. **Corrección humana:** se cambió `PrecioVenta` a `decimal` para precisión monetaria y se validó `StockActual >= 0 && StockMinimo >= 0 && PrecioVenta >= 0 && !string.IsNullOrWhiteSpace(Codigo)`. |
| **Pruebas ejecutadas** | Validación de estados `Agotado`, `Stock Bajo`, `Disponible` e invariantes de rol/estatus: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(models): entidades Refaccion y Usuario con invariantes de dominio` |
| **Responsable** | Ortega Coronado César David |

---

## Bloque B: F02 – CU1 Registrar venta (Ortega Coronado César David)

### Ficha 07 – F02 (CU1): Modelos `Venta` y `DetalleVenta`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F02 CU1 Registrar venta – Tarea T01: Definir modelos de cabecera y detalle de venta |
| **Archivos de contexto** | `constitution.md`, `F02-CU1-registrar-venta/especificaciones.md`, `F02-CU1-registrar-venta/plan.md` |
| **Prompt enviado** | *"Implementa las clases `Venta` y `DetalleVenta` en `SIGERE.Models` alineadas a las columnas de SQL Server, usando `decimal` para importes y propiedad calculada `Subtotal => Cantidad * PrecioUnitario`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA generó `Subtotal` como propiedad con `set;` manual, lo que podía desincronizarse al cambiar la cantidad en el carrito. **Corrección humana:** se convirtió `Subtotal` en propiedad de solo lectura calculada dinámicamente y se inicializó `Detalles = new List<DetalleVenta>()`. |
| **Pruebas ejecutadas** | `PT-01`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(ventas): modelos Venta y DetalleVenta` |
| **Responsable** | Ortega Coronado César David |

---

### Ficha 08 – F02 (CU1): Patrón Strategy para tarifas de descuento (`IEstrategiaDescuento`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F02 CU1 Registrar venta – Tarea T02: Implementar interfaz y estrategias concretas de descuento |
| **Archivos de contexto** | `constitution.md`, `F02-CU1-registrar-venta/especificaciones.md`, `F02-CU1-registrar-venta/plan.md` |
| **Prompt enviado** | *"Con base en `plan.md`, implementa `IEstrategiaDescuento` y las clases `DescuentoPublicoGeneral` (0%), `DescuentoTallerTecnico` (10%) y `DescuentoMayoreo` (15% únicamente a partir de 5 piezas)."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA aplicó el 15% de mayoreo sobre cualquier cantidad sin evaluar `totalPiezas`. **Corrección humana:** se incorporó la regla `totalPiezas >= 5 ? subtotal * PorcentajeDescuento : 0m` en `DescuentoMayoreo` para cumplir exactamente el criterio `PT-03`. |
| **Pruebas ejecutadas** | `PT-01`, `PT-02`, `PT-03`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(patterns): patron Strategy IEstrategiaDescuento` |
| **Responsable** | Ortega Coronado César David |

---

### Ficha 09 – F02 (CU1): Persistencia transaccional de venta pendiente (`VentaDAO`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F02 CU1 Registrar venta – Tarea T03: Implementar `IVentaDAO` y `RegistrarVentaPendiente` |
| **Archivos de contexto** | `constitution.md`, `F02-CU1-registrar-venta/plan.md`, `SIGERE/DataAccess/ConexionBD.cs` |
| **Prompt enviado** | *"Crea la interfaz `IVentaDAO` y el método `VentaDAO.RegistrarVentaPendiente(Venta, out string)` insertando en `Ventas` con `OUTPUT INSERTED.idVenta` y luego en `DetalleVentas` dentro de una `SqlTransaction`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | El código sugerido usaba `SCOPE_IDENTITY()` fuera de transacción y concatenaba el `tipoCliente` en el SQL. **Corrección humana:** se parametrizaron todos los valores (`AddWithValue`), se usó `OUTPUT INSERTED.idVenta` y se envolvió todo en `try/catch` con `tx.Rollback()`. |
| **Pruebas ejecutadas** | `PT-01`, `PT-04`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): registro transaccional de ventas pendientes en VentaDAO` |
| **Responsable** | Ortega Coronado César David |

---

### Ficha 10 – F02 (CU1): `VentaController` y vista `FrmPuntoVenta`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F02 CU1 Registrar venta – Tarea T04 y T05: Controlador de ventas y pantalla de punto de venta |
| **Archivos de contexto** | `constitution.md`, `F02-CU1-registrar-venta/especificaciones.md`, `F02-CU1-registrar-venta/plan.md` |
| **Prompt enviado** | *"Implementa `VentaController` con inyección de `IVentaDAO`/`IInventarioDAO` y `FrmPuntoVenta` con buscador, carrito en `BindingList<DetalleVenta>`, selector de estrategia de descuento y suscripción a `InventarioSubject`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La vista sugerida permitía agregar la misma refacción en filas duplicadas y no validaba el stock acumulado al sumar cantidades. **Corrección humana:** se buscó `existente` por `IdRefaccion`, se validó `totalSolicitado > r.StockActual` antes de sumar y se ocultó la columna `IdRefaccion`. |
| **Pruebas ejecutadas** | `PT-01`, `PT-02`, `PT-03`, `PT-04`, `PT-05`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(ventas): VentaController y FrmPuntoVenta auditados` |
| **Responsable** | Ortega Coronado César David |

---

## Bloque C: F03 – CU2 Cobrar venta (Ortega Coronado César David)

### Ficha 11 – F03 (CU2): Patrón Strategy para medios de pago (`IEstrategiaPago`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F03 CU2 Cobrar venta – Tarea T01: Implementar estrategias de Efectivo, Tarjeta y Transferencia |
| **Archivos de contexto** | `constitution.md`, `F03-CU2-cobrar-venta/especificaciones.md`, `F03-CU2-cobrar-venta/plan.md` |
| **Prompt enviado** | *"Implementa `ResultadoPago`, `IEstrategiaPago` y las clases `PagoEfectivoStrategy`, `PagoTarjetaStrategy` (mín. 4 caracteres de referencia) y `PagoTransferenciaStrategy` (mín. 6 caracteres SPEI)."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA no devolvía el monto faltante en efectivo ni anteponía prefijos de trazabilidad a las referencias. **Corrección humana:** se añadió el cálculo `totalPagar - montoRecibido` en el mensaje de error y los prefijos normalizados `EFECTIVO`, `TARJ-{ref}` y `SPEI-{ref}`. |
| **Pruebas ejecutadas** | `PT-06`, `PT-07`, `PT-08`, `PT-09`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(patterns): patron Strategy IEstrategiaPago` |
| **Responsable** | Ortega Coronado César David |

---

### Ficha 12 – F03 (CU2): Consultas de ventas pendientes y detalles en `VentaDAO`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F03 CU2 Cobrar venta – Tarea T02a: Consultas parametrizadas para bandeja de caja |
| **Archivos de contexto** | `constitution.md`, `F03-CU2-cobrar-venta/plan.md`, `SIGERE/Database/VentaDAO.cs` |
| **Prompt enviado** | *"Agrega a `VentaDAO` los métodos `ObtenerVentasPorEstatus(string estatus)` haciendo JOIN con `Usuarios` y `ObtenerDetallesVenta(int idVenta)` haciendo JOIN con `Productos`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La consulta sugerida usaba `SELECT *` y no ordenaba las ventas más recientes primero. **Corrección humana:** se explicitaron todas las columnas necesarias, se manejó `?? string.Empty` contra nulos y se agregó `ORDER BY v.FECHA_VENTA DESC`. |
| **Pruebas ejecutadas** | Carga de ventas `Pendiente` y `Pagada` con sus detalles asociados: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): consultas de bandeja y detalles de venta en VentaDAO` |
| **Responsable** | Ortega Coronado César David |

---

### Ficha 13 – F03 (CU2): Transacción atómica de cobro y descuento de stock (`VentaDAO`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F03 CU2 Cobrar venta – Tarea T02b: Confirmación de cobro, descuento de inventario y kardex |
| **Archivos de contexto** | `constitution.md`, `F03-CU2-cobrar-venta/especificaciones.md`, `F03-CU2-cobrar-venta/plan.md` |
| **Prompt enviado** | *"Implementa `ConfirmarCobroYDescontarStock` en `VentaDAO` dentro de una transacción SQL que cambie la venta a `Pagada`, descuente `EXISTENCIA` en `Productos` e inserte el movimiento `'Salida por Venta'` en `MovimientosInventario`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La versión inicial permitía cobrar dos veces la misma venta y dejar `EXISTENCIA` negativa. **Corrección humana:** se blindaron los `UPDATE` con `WHERE idVenta = @idVenta AND ESTATUS = 'Pendiente'` y `WHERE IdProducto = @idProducto AND EXISTENCIA >= @cantidad`, lanzando excepción y `tx.Rollback()` si `ExecuteNonQuery() == 0`. |
| **Pruebas ejecutadas** | `PT-06`, `PT-10`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): transaccion segura de cobro y descuento de existencias` |
| **Responsable** | Ortega Coronado César David |

---

### Ficha 14 – F03 (CU2): `CajaController`, comprobante de venta y vista `FrmCajaCobro`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F03 CU2 Cobrar venta – Tarea T03 y T04: Controlador de caja, notificación Observer y vista de cobro |
| **Archivos de contexto** | `constitution.md`, `F03-CU2-cobrar-venta/especificaciones.md`, `F03-CU2-cobrar-venta/plan.md` |
| **Prompt enviado** | *"Crea `CajaController` con `ProcesarCobro` (notificando a `InventarioSubject` tras el cobro) y `GenerarTextoComprobante`, junto con `FrmCajaCobro` habilitando monto o referencia según la estrategia elegida."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | Al recargar la tabla tras cobrar, la vista borraba el comprobante recién emitido antes de que el cajero pudiera leerlo. **Corrección humana:** se agregó el parámetro `conservarComprobante: true` en `CargarVentas` y se desacopló temporalmente `SelectionChanged` durante el refresco. |
| **Pruebas ejecutadas** | `PT-06`, `PT-07`, `PT-08`, `PT-09`, `PT-10`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(caja): CajaController, comprobante y FrmCajaCobro auditados` |
| **Responsable** | Ortega Coronado César David |

---

## Bloque D: F04 – CU3 Consultar disponibilidad (Sebastian Nuño Melendrez)

### Ficha 15 – F04 (CU3): Patrón Observer (`IObservadorInventario`, `EventoInventario`, `InventarioSubject`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F04 CU3 Consultar disponibilidad – Tarea T02: Implementación del núcleo del patrón Observer |
| **Archivos de contexto** | `constitution.md`, `F04-CU3-consultar-disponibilidad/plan.md` |
| **Prompt enviado** | *"Implementa el patrón Observer en `SIGERE.Patterns.Observer` con `IObservadorInventario`, `EventoInventario` e `InventarioSubject` como Singleton thread-safe con métodos `Suscribir`, `Desuscribir` y `Notificar`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La iteración en `Notificar` recorría directamente `_observadores`, lo que lanza `InvalidOperationException` si un observador se desuscribe durante el evento. **Corrección humana:** se cambió a `foreach (var obs in _observadores.ToArray())` y se evitó suscribir duplicados. |
| **Pruebas ejecutadas** | `PT-13`, `PT-14`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(patterns): patron Observer thread-safe para eventos de inventario` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 16 – F04 (CU3): Acceso a datos de inventario (`IInventarioDAO` e `InventarioDAO`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F04 CU3 Consultar disponibilidad – Tarea T03: Consultas filtradas de refacciones y categorías |
| **Archivos de contexto** | `constitution.md`, `F04-CU3-consultar-disponibilidad/plan.md`, `SIGERE/DataAccess/ConexionBD.cs` |
| **Prompt enviado** | *"Crea `IInventarioDAO` e `InventarioDAO` con `BuscarRefacciones(filtroTexto, categoria, estadoStock)` usando parámetros SQL y `ObtenerCategorias()` incluyendo `'Todas'` al inicio."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA fallaba cuando `UBICACION` venía `NULL` desde SQL Server. **Corrección humana:** se validó `dr["UBICACION"] != DBNull.Value` asignando `"Sin asignar"` por defecto y se filtró `estadoStock` contra la propiedad calculada `r.EstadoStock`. |
| **Pruebas ejecutadas** | `PT-11`, `PT-12`, `PT-15`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): consultas de disponibilidad y categorias en InventarioDAO` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 17 – F04 (CU3): Controlador `ConsultaInventarioController`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F04 CU3 Consultar disponibilidad – Tarea T04: Capa de control desacoplada mediante DIP |
| **Archivos de contexto** | `constitution.md`, `F04-CU3-consultar-disponibilidad/plan.md`, `SIGERE/Database/IInventarioDAO.cs` |
| **Prompt enviado** | *"Implementa `ConsultaInventarioController` recibiendo `IInventarioDAO? dao = null` en el constructor para cumplir DIP, exponiendo `Consultar(texto, categoria, estado)` y `ObtenerCategorias()`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA instanciaba `new InventarioDAO()` de forma fija en un campo privado sin constructor inyectable. **Corrección humana:** se refactorizó a inyección por constructor opcional (`_dao = dao ?? new InventarioDAO()`) para permitir pruebas aisladas y respetar DIP. |
| **Pruebas ejecutadas** | `PT-11`, `PT-12`, `PT-15`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(inventario): ConsultaInventarioController respetando DIP` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 18 – F04 (CU3): Vista `FrmConsultaDisponibilidad` con Observer y accesibilidad
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F04 CU3 Consultar disponibilidad – Tarea T05: Pantalla de consulta en tiempo real |
| **Archivos de contexto** | `constitution.md`, `F04-CU3-consultar-disponibilidad/especificaciones.md`, `F04-CU3-consultar-disponibilidad/plan.md` |
| **Prompt enviado** | *"Construye `FrmConsultaDisponibilidad` implementando `IObservadorInventario`, con filtros, tabla con `CellFormatting` para Stock Bajo/Agotado, ficha inferior de refacción seleccionada y etiqueta de notificación en vivo."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | El código inicial no verificaba `IsDisposed` ni `InvokeRequired` en `AlActualizarInventario` y olvidó desuscribirse en `OnFormClosed`. **Corrección humana:** se añadió guarda `if (this.IsDisposed || !this.IsHandleCreated) return;`, `BeginInvoke` y `InventarioSubject.Instancia.Desuscribir(this)`. |
| **Pruebas ejecutadas** | `PT-11`, `PT-12`, `PT-13`, `PT-14`, `PT-15`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(inventario): FrmConsultaDisponibilidad con suscripcion Observer` |
| **Responsable** | Sebastian Nuño Melendrez |

---

## Bloque E: F05 – CU4 Actualizar inventario / Recepción (Sebastian Nuño Melendrez)

### Ficha 19 – F05 (CU4): Modelo `ItemRecepcion`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F05 CU4 Actualizar inventario – Tarea T01: Modelo de línea de lote de recepción |
| **Archivos de contexto** | `constitution.md`, `F05-CU4-actualizar-inventario/especificaciones.md` |
| **Prompt enviado** | *"Crea el modelo `ItemRecepcion` en `SIGERE.Models` con `IdRefaccion`, `Codigo`, `Nombre`, `StockAnterior`, `CantidadRecibida` y propiedad calculada `StockResultante`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA almacenaba `StockResultante` como campo editable. **Corrección humana:** se definió como expresión calculada `StockAnterior + CantidadRecibida` para garantizar el invariante del lote al acumular cantidades. |
| **Pruebas ejecutadas** | `PT-16`, `PT-20`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(recepcion): modelo ItemRecepcion con StockResultante calculado` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 20 – F05 (CU4): Registro transaccional de lotes en `InventarioDAO`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F05 CU4 Actualizar inventario – Tarea T02: Persistencia atómica de entradas y kardex |
| **Archivos de contexto** | `constitution.md`, `F05-CU4-actualizar-inventario/plan.md`, `SIGERE/Database/InventarioDAO.cs` |
| **Prompt enviado** | *"Agrega `RegistrarLoteRecepcion` a `InventarioDAO` usando `SqlTransaction` para sumar `EXISTENCIA` en `Productos` e insertar cada partida en `MovimientosInventario` con usuario, tipo y folio."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | El código generado no validaba `CantidadRecibida <= 0` ni que el `UPDATE` afectara al menos 1 fila. **Corrección humana:** se añadieron ambas validaciones dentro del ciclo lanzando `InvalidOperationException` para forzar `tx.Rollback()` ante cualquier inconsistencia. |
| **Pruebas ejecutadas** | `PT-16`, `PT-19`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): RegistrarLoteRecepcion transaccional en InventarioDAO` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 21 – F05 (CU4): `RecepcionInventarioController` y publicación Observer
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F05 CU4 Actualizar inventario – Tarea T03: Controlador de recepción y emisión de eventos |
| **Archivos de contexto** | `constitution.md`, `F05-CU4-actualizar-inventario/especificaciones.md`, `F05-CU4-actualizar-inventario/plan.md` |
| **Prompt enviado** | *"Implementa `RecepcionInventarioController` validando folio obligatorio y sesión activa antes de invocar `_dao.RegistrarLoteRecepcion`, y notificando un `EventoInventario` mediante `InventarioSubject.Instancia.Notificar`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA disparaba la notificación Observer sin comprobar el booleano de retorno `ok`. **Corrección humana:** se condicionó estrictamente `if (ok)` para evitar falsos refrescos si la transacción en BD falla, y se aplicó `folio.Trim()`. |
| **Pruebas ejecutadas** | `PT-16`, `PT-17`, `PT-18`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(recepcion): RecepcionInventarioController con evento Observer` |
| **Responsable** | Sebastian Nuño Melendrez |

---

### Ficha 22 – F05 (CU4): Vista `FrmRecepcionMercancia`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F05 CU4 Actualizar inventario – Tarea T04: Formulario de captura de lotes y confirmación |
| **Archivos de contexto** | `constitution.md`, `F05-CU4-actualizar-inventario/especificaciones.md`, `F05-CU4-actualizar-inventario/plan.md` |
| **Prompt enviado** | *"Construye `FrmRecepcionMercancia` implementando `IObservadorInventario`, con combo de tipo de movimiento, folio, selector de refacción, cantidad, `DataGridView` ligado a `BindingList<ItemRecepcion>` y botones Agregar/Quitar/Confirmar."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | Al agregar la misma refacción dos veces se duplicaba en la tabla y el `DataGridView` no refrescaba la columna `StockResultante`. **Corrección humana:** se implementó acumulación sobre `existente` seguida de `dgvLote.Refresh()` y recarga automática del combo al recibir eventos Observer. |
| **Pruebas ejecutadas** | `PT-16`, `PT-17`, `PT-18`, `PT-19`, `PT-20`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(recepcion): FrmRecepcionMercancia con manejo de lotes` |
| **Responsable** | Sebastian Nuño Melendrez |

---

## Bloque F: F06 – CU5 Generar orden de compra (Reyes Chávez Luis Alejandro)

### Ficha 23 – F06 (CU5): Modelos de compras y stock crítico
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F06 CU5 Generar orden de compra – Tarea T01: Modelos `OrdenCompra`, `DetalleOrdenCompra` y `RefaccionStockCritico` |
| **Archivos de contexto** | `constitution.md`, `F06-CU5-generar-orden-compra/especificaciones.md` |
| **Prompt enviado** | *"Crea los modelos `OrdenCompra`, `DetalleOrdenCompra` y `RefaccionStockCritico` incluyendo `CantidadSugerida` (diferencia hasta `StockMaximo`) y `SubtotalEstimado`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | Si `StockMaximo` era menor o igual a `StockActual` en datos mal configurados, la fórmula sugerida devolvía 0 o negativo. **Corrección humana:** se blindó `CantidadSugerida` con `StockMaximo > StockActual ? StockMaximo - StockActual : (StockMinimo - StockActual) + 1`. |
| **Pruebas ejecutadas** | `PT-21`, `PT-22`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(compras): modelos OrdenCompra y RefaccionStockCritico` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 24 – F06 (CU5): Patrón Factory Method (`OrdenCompraFactory`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F06 CU5 Generar orden de compra – Tarea T02: Fábrica abstracta y fábricas Automática y Manual |
| **Archivos de contexto** | `constitution.md`, `F06-CU5-generar-orden-compra/especificaciones.md`, `F06-CU5-generar-orden-compra/plan.md` |
| **Prompt enviado** | *"Implementa el patrón Factory Method con `OrdenCompraFactory` (`CrearOrden` y método abstracto `CalcularCantidadSolicitada`), `OrdenAutomaticaStockMaximoFactory` y `OrdenManualPersonalizadaFactory`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA no validaba que todas las refacciones enviadas a `CrearOrden` pertenecieran al mismo `idProveedor`. **Corrección humana:** se agregó la guarda `if (refacciones.Any(r => r.IdProveedor != idProveedor)) throw new InvalidOperationException(...)` y validación `cantidad <= 0`. |
| **Pruebas ejecutadas** | `PT-21`, `PT-22`, `PT-23`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(patterns): patron Factory Method OrdenCompraFactory` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 25 – F06 (CU5): Persistencia de órdenes y alertas (`OrdenCompraDAO`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F06 CU5 Generar orden de compra – Tarea T03: `IOrdenCompraDAO` y `OrdenCompraDAO` |
| **Archivos de contexto** | `constitution.md`, `F06-CU5-generar-orden-compra/plan.md`, `SIGERE/DataAccess/ConexionBD.cs` |
| **Prompt enviado** | *"Implementa `IOrdenCompraDAO` y `OrdenCompraDAO` con consultas de productos en stock crítico (`EXISTENCIA <= STOCK_MINIMO`), registro transaccional de orden con detalles, listado histórico y actualización de estado."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | Al cargar alertas críticas, `CantidadManual` quedaba en `0`, dificultando editar en modo manual. **Corrección humana:** se inicializó `item.CantidadManual = item.CantidadSugerida;` al leer cada fila y se asignó `orden.IdOrdenCompra = idOrden` tras `tx.Commit()`. |
| **Pruebas ejecutadas** | `PT-21`, `PT-23`, `PT-25`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): OrdenCompraDAO transaccional y consultas de stock critico` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 26 – F06 (CU5): `OrdenCompraController` y vista `FrmOrdenesCompra`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F06 CU5 Generar orden de compra – Tarea T04 y T05: Agrupación por proveedor y pantalla de reabastecimiento |
| **Archivos de contexto** | `constitution.md`, `F06-CU5-generar-orden-compra/especificaciones.md`, `F06-CU5-generar-orden-compra/plan.md` |
| **Prompt enviado** | *"Implementa `OrdenCompraController` agrupando refacciones seleccionadas por `IdProveedor` con LINQ y validando estados con `HashSet<string>`, junto con `FrmOrdenesCompra` con checkboxes, radios de modo e historial."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | Al escribir texto no numérico en la celda `CantidadManual` del `DataGridView`, WinForms lanzaba un cuadro de excepción técnica no controlada. **Corrección humana:** se suscribió `dgvCriticos.DataError` con mensaje claro en español y se llamó a `dgvCriticos.EndEdit()` antes de leer las filas marcadas. |
| **Pruebas ejecutadas** | `PT-21`, `PT-22`, `PT-23`, `PT-24`, `PT-25`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(compras): OrdenCompraController y FrmOrdenesCompra auditados` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

## Bloque G: F07 – CU7 Gestionar usuarios (Reyes Chávez Luis Alejandro)

### Ficha 27 – F07 (CU7): Patrón Factory Method con BCrypt (`UsuarioFactory`)
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F07 CU7 Gestionar usuarios – Tarea T02: `UsuarioFactory`, `GerenteFactory` y `VendedorFactory` |
| **Archivos de contexto** | `constitution.md`, `F07-CU7-gestionar-usuarios/especificaciones.md`, `F07-CU7-gestionar-usuarios/plan.md` |
| **Prompt enviado** | *"Implementa el patrón Factory Method `UsuarioFactory` con subclases `GerenteFactory` y `VendedorFactory`, validando longitud de usuario (>=4), contraseña (>=8), formato de correo y cifrado con `BCrypt.Net.BCrypt.HashPassword`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La IA usaba `workFactor` por defecto y no normalizaba mayúsculas/espacios en `NombreUsuario`. **Corrección humana:** se fijó `workFactor: 12`, se normalizó con `.Trim().ToLowerInvariant()` y se validó `usuario.EsInvarianteValido()` antes de retornar. |
| **Pruebas ejecutadas** | `PT-26`, `PT-27`, `PT-28`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(patterns): patron Factory Method UsuarioFactory con BCrypt` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 28 – F07 (CU7): Operaciones CRUD parametrizadas en `UsuarioDAO`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F07 CU7 Gestionar usuarios – Tarea T03: `IUsuarioDAO` y `UsuarioDAO` (Alta, Consulta, Edición y Baja) |
| **Archivos de contexto** | `constitution.md`, `F07-CU7-gestionar-usuarios/plan.md`, `SIGERE/Database/UsuarioDAO.cs` |
| **Prompt enviado** | *"Agrega a `UsuarioDAO` los métodos `ObtenerTodos`, `CrearUsuario`, `ActualizarUsuario` (recalculando hash BCrypt solo si se captura nueva contraseña), `CambiarEstatusUsuario` y `EliminarUsuarioFisico`."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La consulta `ObtenerTodos` traía la columna `PASSWORD` y `ActualizarUsuario` sobrescribía la contraseña con cadena vacía cuando no se quería cambiar. **Corrección humana:** se excluyó `PASSWORD` del `SELECT` de listado y se bifurcó el `UPDATE` según `!string.IsNullOrWhiteSpace(nuevaPasswordPlano)`. |
| **Pruebas ejecutadas** | `PT-26`, `PT-27`, `PT-30`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(db): CRUD seguro con BCrypt en UsuarioDAO` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 29 – F07 (CU7): `GestionUsuariosController` y manejo de restricciones SQL
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F07 CU7 Gestionar usuarios – Tarea T04: Reglas de negocio, protección de sesión y captura de códigos SQL |
| **Archivos de contexto** | `constitution.md`, `F07-CU7-gestionar-usuarios/especificaciones.md`, `F07-CU7-gestionar-usuarios/plan.md` |
| **Prompt enviado** | *"Implementa `GestionUsuariosController` seleccionando `GerenteFactory` o `VendedorFactory`, bloqueando autodesactivación y autoeliminación del usuario en sesión, y manejando errores de duplicado y llaves foráneas."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | Al eliminar un usuario con ventas registradas, SQL Server lanzaba una excepción sin controlar (error 547). **Corrección humana:** se atrapó `SqlException ex when (ex.Number == 547)` aplicando baja lógica (`CambiarEstatusUsuario(..., "Inactivo")`) y `2601 || 2627` para mostrar mensaje amigable de usuario duplicado. |
| **Pruebas ejecutadas** | `PT-28`, `PT-29`, `PT-30`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(usuarios): GestionUsuariosController con proteccion de sesion y baja logica` |
| **Responsable** | Reyes Chávez Luis Alejandro |

---

### Ficha 30 – F07 (CU7): Vista `FrmGestionUsuarios`
| Elemento | Detalle |
|---|---|
| **Función y tarea** | F07 CU7 Gestionar usuarios – Tarea T05: Pantalla CRUD de administración de personal |
| **Archivos de contexto** | `constitution.md`, `F07-CU7-gestionar-usuarios/especificaciones.md`, `F07-CU7-gestionar-usuarios/plan.md` |
| **Prompt enviado** | *"Construye `FrmGestionUsuarios` con tabla de usuarios a la izquierda, panel de captura a la derecha usando `UseSystemPasswordChar = true`, botones Limpiar/Crear/Actualizar/Eliminar y confirmación antes de dar de baja."* |
| **Herramienta** | Gemini / GitHub Copilot |
| **Código sugerido vs. corregido** | La vista inicial exponía la columna `Password` en el `DataGridView` y eliminaba sin pedir confirmación. **Corrección humana:** se ocultó `dgvUsuarios.Columns["Password"].Visible = false`, se agregó diálogo `MessageBoxButtons.YesNo` previo a eliminar y limpieza automática tras cada operación exitosa. |
| **Pruebas ejecutadas** | `PT-26`, `PT-27`, `PT-28`, `PT-29`, `PT-30`: Pasó |
| **Evidencia en Git** | Commit en rama `main` – `feat(usuarios): FrmGestionUsuarios auditado y conectado a controlador` |
| **Responsable** | Reyes Chávez Luis Alejandro |