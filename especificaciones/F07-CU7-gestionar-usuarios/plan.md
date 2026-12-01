# Plan de diseño: F07 – CU7 Gestionar usuarios

**Responsable:** Reyes Chávez Luis Alejandro

## Clases por capa (Arquitectura MVC)
| Capa | Clase / Interfaz | Ruta en repositorio | Responsabilidad |
|---|---|---|---|
| **Vista** | `FrmGestionUsuarios` | `SIGERE/Views/FrmGestionUsuarios.cs` | Listado de usuarios, formulario CRUD con confirmación antes de eliminar y mensajes claros. |
| **Controlador** | `GestionUsuariosController` | `SIGERE/Controllers/GestionUsuariosController.cs` | Selecciona fábrica de usuario, valida edición/baja, protege cuenta en sesión y maneja códigos SQL 2601/2627/547. |
| **Modelo** | `Usuario`, `SesionUsuario` | `SIGERE/Models/` | Entidad de usuario con verificación de invariante `EsInvarianteValido()`. |
| **Patrón GoF** | `UsuarioFactory`, `GerenteFactory`, `VendedorFactory` | `SIGERE/Patterns/Factory/UsuarioFactory.cs` | Encapsula la creación segura de cuentas por rol con validación y cifrado BCrypt. |
| **Acceso a Datos** | `IUsuarioDAO`, `UsuarioDAO` | `SIGERE/Database/` | Operaciones CRUD parametrizadas en tabla `Usuarios`. |

## Patrón GoF aplicado: Factory Method (Creacional)
- **Problema:** Crear usuarios con distintos roles directamente en el controlador o la vista dispersa las validaciones de credenciales, normalización de texto y cifrado BCrypt, aumentando el riesgo de crear cuentas inválidas o sin hash.
- **Solución:** Definir la clase abstracta `UsuarioFactory` con el método `CrearUsuario(...)` que valida precondiciones, aplica BCrypt (`workFactor: 12`), asigna el rol mediante la propiedad abstracta `RolAsignado` implementada por `GerenteFactory` y `VendedorFactory`, y verifica `EsInvarianteValido()`.
- **Relación con SOLID:** Refuerza **Responsabilidad Única (SRP)** (la construcción segura vive en las fábricas) y **Inversión de Dependencias (DIP)** (el controlador depende de `UsuarioFactory` e `IUsuarioDAO`).

## Diagrama UML (PlantUML)
```plantuml
@startuml
abstract class UsuarioFactory {
  #{abstract} RolAsignado : string
  +CrearUsuario(nombre: string, nombreUsuario: string, passwordPlano: string, correo: string, telefono: string) : Usuario
}
class GerenteFactory {
  #RolAsignado : string
}
class VendedorFactory {
  #RolAsignado : string
}
class GestionUsuariosController {
  -_dao : IUsuarioDAO
  +ListarUsuarios() : List<Usuario>
  +RegistrarUsuario(...) : int
  +EditarUsuario(...) : bool
  +EliminarUsuario(idUsuarioObjetivo: int) : bool
}
UsuarioFactory <|-- GerenteFactory
UsuarioFactory <|-- VendedorFactory
GestionUsuariosController ..> UsuarioFactory
@enduml
```

## Contratos de métodos clave
- **`UsuarioFactory.CrearUsuario(string nombre, string nombreUsuario, string passwordPlano, string correo, string telefono)`**
  - `@pre`: `!string.IsNullOrWhiteSpace(nombre) && nombreUsuario.Trim().Length >= 4 && passwordPlano.Length >= 8`
  - `@post`: Retorna `Usuario` con `Password` cifrado en BCrypt, `Estatus == "Activo"`, `Rol == RolAsignado` y `EsInvarianteValido() == true`.
- **`Usuario.EsInvarianteValido()`**
  - `@inv`: `(Estatus == "Activo" || Estatus == "Inactivo") && (Rol == "Gerente" || Rol == "Vendedor") && !string.IsNullOrWhiteSpace(NombreUsuario)`.
