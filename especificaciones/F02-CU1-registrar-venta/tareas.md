# Tareas: F02 – CU1 Registrar venta

**Responsable:** Ortega Coronado César David

| ID | Tarea | Responsable | Evidencia / Archivo | Estado |
|---|---|---|---|---|
| T01 | Definir modelos `Venta` y `DetalleVenta` con cálculo de subtotal | Ortega Coronado César David | `SIGERE/Models/Venta.cs`, `DetalleVenta.cs` | Terminada |
| T02 | Implementar interfaz `IEstrategiaDescuento` y estrategias concretas (Público, Taller, Mayoreo) | Ortega Coronado César David | `SIGERE/Patterns/Strategy/IEstrategiaDescuento.cs` | Terminada |
| T03 | Implementar `IVentaDAO` y `VentaDAO.RegistrarVentaPendiente` con transacción SQL | Ortega Coronado César David | `SIGERE/Database/IVentaDAO.cs`, `VentaDAO.cs` | Terminada |
| T04 | Implementar `VentaController` con inyección de DAOs y cambio dinámico de estrategia | Ortega Coronado César David | `SIGERE/Controllers/VentaController.cs` | Terminada |
| T05 | Construir vista `FrmPuntoVenta` conectada al controlador y suscrita a `InventarioSubject` | Ortega Coronado César David | `SIGERE/Views/FrmPuntoVenta.cs` | Terminada |
| T06 | Ejecutar pruebas manuales Given-When-Then (`PT-01` a `PT-05`) y auditar código | Ortega Coronado César David | Capturas TDD y commit en rama `main` | Terminada |
