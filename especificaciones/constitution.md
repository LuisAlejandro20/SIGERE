# Reglas del proyecto: SIGERE – Sistema de Gestión de Refacciones Electrónicas (Equipo 5)

**Cliente:** Electrónica Aranda  
**Integrantes:**
- **Ortega Coronado César David** — F02 (CU1 Registrar venta) y F03 (CU2 Cobrar venta)
- **Sebastian Nuño Melendrez (22330482)** — F04 (CU3 Consultar disponibilidad) y F05 (CU4 Actualizar inventario)
- **Reyes Chávez Luis Alejandro** — F06 (CU5 Generar orden de compra) y F07 (CU7 Gestionar usuarios)

## Arquitectura
- **Patrón MVC multicapa:** separación estricta en `Views/`, `Controllers/`, `Models/`, `DataAccess/` + `Database/` (DAOs e interfaces) y `Patterns/`.
- Las vistas (`Windows Forms`) no contienen lógica de negocio ni consultas SQL directas; toda operación pasa por su controlador.
- Los controladores dependen de interfaces de acceso a datos (`IVentaDAO`, `IInventarioDAO`, `IOrdenCompraDAO`, `IUsuarioDAO`) respetando el principio de Inversión de Dependencias (**DIP**).
- Toda operación crítica que modifica múltiples tablas en SQL Server se ejecuta dentro de una transacción (`SqlTransaction`) con `Commit()` y `Rollback()`.

## Diseño
- Cada clase y método cumple con el principio de Responsabilidad Única (**SRP**).
- Los métodos clave de negocio y modelos documentan y validan contratos (`@pre`, `@post`, `@inv`).
- **Patrones de diseño GoF aprobados e implementados:**
  - **Singleton (Creacional):** `SesionUsuario` (sesión activa) e `InventarioSubject` (canal de eventos de inventario).
  - **Strategy (Comportamiento):** `IEstrategiaDescuento` (F02 / CU1) e `IEstrategiaPago` (F03 / CU2).
  - **Observer (Comportamiento):** `InventarioSubject`, `IObservadorInventario` y `EventoInventario` (F04 / CU3 y F05 / CU4).
  - **Factory Method (Creacional):** `OrdenCompraFactory` (F06 / CU5) y `UsuarioFactory` (F07 / CU7).

## Tecnología y convenciones
- **Lenguaje y plataforma:** C# (.NET 8, Windows Forms).
- **Base de datos:** SQL Server mediante `Microsoft.Data.SqlClient` con consultas 100% parametrizadas.
- **Seguridad:** Cifrado de contraseñas con `BCrypt.Net-Next` (`workFactor: 12`); cadena de conexión obtenida desde variable de entorno `SIGERE_CONNECTION_STRING` o `App.config` (`SIGERE_DB`) a través de `ConexionBD`.
- **Convenciones de nombres:** Clases, métodos y propiedades en `PascalCase`; campos privados en `_camelCase`; variables locales en `camelCase`; nombres descriptivos en español; un archivo por responsabilidad principal.
- **Accesibilidad y usabilidad (WCAG 2.2 / Nielsen):** Etiquetas visibles con atajos de teclado (`&`), propiedad `AccessibleName`, contraste adecuado, y notificaciones de error en texto claro (nunca solo por color).

## Prohibido
- Escribir consultas SQL o reglas de negocio dentro de los formularios (`Views/`).
- Guardar contraseñas en texto plano o escribir credenciales de base de datos en el código fuente.
- Agregar librerías externas no aprobadas por el equipo.
- Generar código con IA sin especificación (`especificaciones.md`), plan (`plan.md`) y auditoría humana previa al commit.
