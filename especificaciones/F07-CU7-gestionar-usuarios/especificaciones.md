# F07 – CU7: Gestionar usuarios (CRUD completo con BCrypt)

**Responsable:** Reyes Chávez Luis Alejandro  
**Prioridad:** Alta | **Puntos:** 2 | **Patrón GoF:** Factory Method (`UsuarioFactory`)

## Caso de uso
- **Actor principal:** Gerente.
- **Precondición:** El usuario inició sesión con rol `Gerente`.
- **Postcondición:** El alta, edición, baja lógica o eliminación física del usuario queda persistida en la tabla `Usuarios` con contraseñas cifradas mediante BCrypt (`workFactor: 12`).

## Escenario principal
1. El gerente abre el módulo **Administración de Usuarios** (`FrmGestionUsuarios`).
2. El sistema lista todos los usuarios registrados ocultando la columna `Password`.
3. **Crear:** El gerente captura nombre completo, usuario de acceso, contraseña (>= 8 caracteres), rol (`Vendedor` o `Gerente`), correo y teléfono, y pulsa **Crear**. `GestionUsuariosController` selecciona `GerenteFactory` o `VendedorFactory`, cifra la contraseña con BCrypt y guarda en BD.
4. **Editar:** El gerente selecciona un usuario de la tabla, modifica sus datos (y opcionalmente una nueva contraseña) y pulsa **Actualizar**.
5. **Eliminar / Dar de baja:** El gerente selecciona un usuario, confirma el diálogo y pulsa **Eliminar / Dar de Baja**. El sistema elimina el registro o, si tiene historial referenciado, cambia su estatus a `Inactivo`.

## Escenarios alternos
- **3a. Datos inválidos:** Nombre vacío, usuario menor a 4 caracteres, contraseña menor a 8 caracteres o correo sin `@`. `UsuarioFactory` lanza `ArgumentException` y muestra advertencia sin guardar.
- **3b. Usuario duplicado:** SQL Server devuelve error 2601 o 2627. El controlador muestra `"El nombre de usuario '{usuario}' ya está registrado."`.
- **4a. Autodesactivación:** El gerente intenta cambiar a `Inactivo` su propia cuenta en sesión. El controlador bloquea la operación con `"No puedes desactivar tu propia cuenta mientras tienes la sesión abierta."`.
- **5a. Autoeliminación:** El gerente intenta eliminar su propia cuenta en sesión. El controlador lanza `"No puedes eliminar tu propio usuario en sesión."`.
- **5b. Restricción de llave foránea (SQL 547):** El usuario tiene ventas o movimientos asociados. `GestionUsuariosController` captura el error 547 y ejecuta baja lógica (`ESTATUS = 'Inactivo'`).

## Reglas de negocio
- Ninguna contraseña se almacena en texto plano; todas se cifran con `BCrypt.Net.BCrypt.HashPassword(..., workFactor: 12)`.
- El rol solo puede ser `Gerente` o `Vendedor`, y el estatus solo `Activo` o `Inactivo` (`Usuario.EsInvarianteValido()`).
- El nombre de usuario se normaliza en minúsculas y sin espacios extremos.

## Criterios de aceptación (Given-When-Then)
```text
PT-26  Dado un Gerente autenticado y datos válidos con rol "Vendedor" y contraseña de 8+ caracteres
       Cuando pulsa "Crear"
       Entonces VendedorFactory asigna rol "Vendedor", cifra la contraseña con BCrypt y guarda el usuario con estatus "Activo"

PT-27  Dado un Gerente autenticado y datos válidos con rol "Gerente"
       Cuando pulsa "Crear"
       Entonces GerenteFactory asigna rol "Gerente", valida invariantes y registra el nuevo gerente en BD

PT-28  Dado una contraseña de 5 caracteres o un nombre de usuario ya existente en BD
       Cuando el Gerente intenta registrar el usuario
       Entonces el sistema rechaza el alta con un mensaje claro y no inserta el registro

PT-29  Dado el Gerente con sesión activa seleccionando su propia cuenta
       Cuando intenta desactivarla o eliminarla
       Entonces el controlador bloquea la operación mostrando el mensaje de restricción correspondiente

PT-30  Dado un usuario que ya tiene ventas o movimientos asociados en BD (error FK 547)
       Cuando el Gerente confirma eliminarlo
       Entonces el sistema aplica baja lógica cambiando su estatus a "Inactivo" sin perder integridad referencial
```

## Fuera de alcance
- Autenticación inicial y recuperación de acceso (cubiertas en `F01 – Login` del entregable anterior).
