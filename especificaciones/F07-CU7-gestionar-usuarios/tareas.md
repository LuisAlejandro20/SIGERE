# Tareas: F07 – CU7 Gestionar usuarios (CRUD completo con BCrypt)

**Responsable:** Reyes Chávez Luis Alejandro

| ID | Tarea | Responsable | Evidencia / Archivo | Estado |
|---|---|---|---|---|
| T01 | Definir modelo `Usuario` con validación de invariante `EsInvarianteValido()` | Reyes Chávez Luis Alejandro | `SIGERE/Models/Usuario.cs` | Terminada |
| T02 | Implementar patrón Factory Method (`UsuarioFactory`, `GerenteFactory`, `VendedorFactory`) con BCrypt | Reyes Chávez Luis Alejandro | `SIGERE/Patterns/Factory/UsuarioFactory.cs` | Terminada |
| T03 | Implementar operaciones CRUD en `IUsuarioDAO` y `UsuarioDAO` | Reyes Chávez Luis Alejandro | `SIGERE/Database/IUsuarioDAO.cs`, `UsuarioDAO.cs` | Terminada |
| T04 | Implementar `GestionUsuariosController` con protección de sesión activa y baja lógica ante FK 547 | Reyes Chávez Luis Alejandro | `SIGERE/Controllers/GestionUsuariosController.cs` | Terminada |
| T05 | Construir vista `FrmGestionUsuarios` ocultando hash de contraseña y confirmando eliminaciones | Reyes Chávez Luis Alejandro | `SIGERE/Views/FrmGestionUsuarios.cs` | Terminada |
| T06 | Ejecutar pruebas manuales Given-When-Then (`PT-26` a `PT-30`) y auditar código | Reyes Chávez Luis Alejandro | Capturas TDD y commit en rama `main` | Terminada |
