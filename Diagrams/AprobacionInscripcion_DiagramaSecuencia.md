# Diagrama de Secuencia - Aprobación de Inscripción

## Descripción
Este diagrama modela el proceso de aprobación de una inscripción que está en estado "Pendiente", cambiando su estado a "Aprobada" y actualizando la información correspondiente.

## Diagrama de Secuencia (Formato Mermaid)

```mermaid
sequenceDiagram
    actor Administrador
    participant Controller as InscripcionesController
    participant Service as InscripcionService
    participant UoW as UnitOfWork
    participant InscRepo as InscripcionRepository
    participant Inscripcion as Entidad Inscripcion
    participant DB as Base de Datos

    rect rgb(200, 220, 240)
    note right of Administrador: INICIO DEL PROCESO
    Administrador->>Controller: POST Aprobar(inscripcionId)
    activate Controller
    Controller->>Service: AprobarInscripcionAsync(inscripcionId)
    activate Service
    end

    rect rgb(240, 255, 240)
    note right of Service: INICIO DE TRANSACCIÓN
    Service->>UoW: BeginTransactionAsync()
    activate UoW
    UoW-->>Service: Transaction iniciada
    deactivate UoW
    end

    rect rgb(255, 250, 240)
    note right of Service: VALIDACIÓN: OBTENER INSCRIPCIÓN
    Service->>InscRepo: GetInscripcionCompletaAsync(inscripcionId)
    activate InscRepo
    InscRepo->>DB: SELECT i.*, e.*, a.*<br/>FROM Inscripciones i<br/>JOIN Estudiantes e ON i.EstudianteId = e.Id<br/>JOIN Asignaturas a ON i.AsignaturaId = a.Id<br/>WHERE i.Id = inscripcionId
    activate DB
    DB-->>InscRepo: Datos completos de inscripción
    deactivate DB
    InscRepo-->>Service: Inscripcion (con Estudiante y Asignatura)
    deactivate InscRepo

    alt Inscripción no encontrada
        Service-->>Controller: Error: Inscripción no existe
        Controller-->>Administrador: ❌ Mensaje de error
    else Inscripción encontrada
        note right of Service: ✓ Inscripción encontrada
    end
    end

    rect rgb(255, 240, 245)
    note right of Service: VALIDACIÓN: ESTADO ACTUAL
    Service->>Inscripcion: Aprobar()
    activate Inscripcion

    Inscripcion->>Inscripcion: Validar Estado == Pendiente

    alt Estado no es Pendiente
        Inscripcion-->>Service: Exception: Solo se pueden aprobar<br/>inscripciones pendientes
        Service-->>Controller: Error: Estado inválido
        Controller-->>Administrador: ❌ No se puede aprobar
    else Estado es Pendiente
        note right of Inscripcion: ✓ Estado válido para aprobación

        Inscripcion->>Inscripcion: Estado = Aprobada
        Inscripcion->>Inscripcion: FechaActualizacion = DateTime.UtcNow
        Inscripcion-->>Service: Estado actualizado
        deactivate Inscripcion
    end
    end

    rect rgb(240, 248, 255)
    note right of Service: PERSISTENCIA
    Service->>InscRepo: Update(inscripcion)
    activate InscRepo
    InscRepo-->>Service: Marcada para actualización
    deactivate InscRepo

    Service->>UoW: SaveChangesAsync()
    activate UoW
    UoW->>DB: UPDATE Inscripciones<br/>SET Estado = 'Aprobada',<br/>    FechaActualizacion = @fecha<br/>WHERE Id = @inscripcionId
    activate DB
    DB-->>UoW: Registro actualizado
    deactivate DB
    UoW-->>Service: Cambios guardados
    deactivate UoW
    end

    rect rgb(250, 240, 255)
    note right of Service: CONFIRMACIÓN DE TRANSACCIÓN
    Service->>UoW: CommitTransactionAsync()
    activate UoW
    UoW->>DB: COMMIT TRANSACTION
    activate DB
    DB-->>UoW: ✓ Transacción confirmada
    deactivate DB
    UoW-->>Service: void
    deactivate UoW
    end

    rect rgb(220, 255, 220)
    note right of Service: RESPUESTA EXITOSA
    Service->>Service: MapToDto(inscripcion)
    Service-->>Controller: InscripcionResponseDto<br/>(Exitosa = true,<br/>Estado = Aprobada)
    deactivate Service

    Controller->>Controller: TempData["Success"] = "Inscripción aprobada"
    Controller-->>Administrador: ✅ Inscripción aprobada exitosamente
    deactivate Controller
    end

    rect rgb(255, 230, 230)
    note right of Service: MANEJO DE ERRORES
    opt En caso de error (Exception)
        activate Service
        Service->>UoW: RollbackTransactionAsync()
        activate UoW
        UoW->>DB: ROLLBACK TRANSACTION
        activate DB
        DB-->>UoW: Transacción revertida
        deactivate DB
        UoW-->>Service: void
        deactivate UoW
        Service-->>Controller: Error con detalles
        Controller-->>Administrador: ❌ Error al aprobar
        deactivate Service
    end
    end
```

---

## Flujo del Proceso

### 1. **Inicio de la Solicitud**
- El administrador accede a la vista de detalles de una inscripción
- Hace clic en el botón "Aprobar"
- Se envía un POST al controller con el ID de la inscripción

### 2. **Inicio de Transacción**
- El servicio inicia una transacción de base de datos
- Garantiza atomicidad: o se aprueba completamente o no se hace nada

### 3. **Validaciones**

#### Validación 1: Existencia de la Inscripción
- Se obtiene la inscripción completa con datos relacionados (Estudiante y Asignatura)
- **Error posible:** "La inscripción no existe"

#### Validación 2: Estado Actual
- Se verifica que el estado actual sea "Pendiente"
- Solo inscripciones pendientes pueden ser aprobadas
- **Error posible:** "Solo se pueden aprobar inscripciones pendientes"

### 4. **Cambio de Estado**
Si las validaciones son exitosas:
- Se cambia el estado de `Pendiente` a `Aprobada`
- Se actualiza `FechaActualizacion` con la fecha/hora actual
- El cambio se realiza dentro de la entidad (encapsulamiento)

### 5. **Persistencia**
- Se marca la entidad como modificada en el repositorio
- Se ejecuta `SaveChangesAsync()` para persistir el cambio
- Se actualiza solo el registro de la inscripción

### 6. **Confirmación**
- Se confirma la transacción (`COMMIT`)
- Se mapea la entidad a DTO de respuesta
- Se retorna al controller

### 7. **Respuesta al Usuario**
- El controller establece un mensaje de éxito en `TempData`
- Redirige a la vista de detalles de la inscripción
- El usuario ve la inscripción con estado "Aprobada"

### 8. **Manejo de Errores**
Si ocurre cualquier error:
- Se ejecuta `ROLLBACK` para revertir cambios
- Se retorna mensaje de error
- La inscripción mantiene su estado original

---

## Estados de la Inscripción

```
┌──────────┐
│ Pendiente│ ◄─── Estado inicial al crear inscripción
└────┬─────┘
     │
     │ Acción: Aprobar() ✓
     │
     ▼
┌──────────┐
│ Aprobada │ ◄─── Estado después de aprobación
└────┬─────┘
     │
     │ Acción: EstablecerCalificacionFinal()
     │
     ▼
┌────────────┐
│ Completada │ ◄─── Estado final con calificación
└────────────┘
```

---

## Reglas de Negocio

1. **Estado Requerido:** Solo inscripciones en estado "Pendiente" pueden ser aprobadas
2. **Atomicidad:** El cambio de estado es atómico (todo o nada)
3. **Auditoría:** Se registra la fecha de actualización
4. **Transaccionalidad:** Uso de transacciones para garantizar consistencia
5. **Encapsulamiento:** El cambio de estado se realiza mediante método de la entidad

---

## Consultas SQL Generadas

### Obtener Inscripción Completa
```sql
SELECT i.*,
       e.Id, e.Nombre, e.Apellido, e.Matricula, e.Carrera,
       a.Id, a.Codigo, a.Nombre, a.Creditos, a.CupoMaximo
FROM Inscripciones i
INNER JOIN Estudiantes e ON i.EstudianteId = e.Id
INNER JOIN Asignaturas a ON i.AsignaturaId = a.Id
WHERE i.Id = @inscripcionId
```

### Actualizar Estado de Inscripción
```sql
UPDATE Inscripciones
SET Estado = 'Aprobada',
    FechaActualizacion = @fechaActual
WHERE Id = @inscripcionId
```

---

## Código Relacionado

- **Controller:** `Controllers\InscripcionesController.cs` (método `Aprobar`)
- **Servicio:** `Application\Services\InscripcionService.cs` (método `AprobarInscripcionAsync`)
- **Entidad:** `Domain\Entities\Inscripcion.cs` (método `Aprobar`)
- **Repositorio:** `Data\Repositories\InscripcionRepository.cs` (método `GetInscripcionCompletaAsync`)

### Código del Método en la Entidad

```csharp
// Domain/Entities/Inscripcion.cs
public void Aprobar()
{
    if (Estado != EstadoInscripcion.Pendiente)
        throw new InvalidOperationException(
            "Solo se pueden aprobar inscripciones pendientes");

    Estado = EstadoInscripcion.Aprobada;
    FechaActualizacion = DateTime.UtcNow;
}
```

### Código del Servicio

```csharp
// Application/Services/InscripcionService.cs
public async Task<InscripcionResponseDto> AprobarInscripcionAsync(int inscripcionId)
{
    try
    {
        await _unitOfWork.BeginTransactionAsync();

        var inscripcion = await _unitOfWork.Inscripciones
            .GetInscripcionCompletaAsync(inscripcionId);

        if (inscripcion == null)
        {
            return new InscripcionResponseDto
            {
                Exitosa = false,
                Mensaje = "La inscripción no existe"
            };
        }

        inscripcion.Aprobar();  // Cambio de estado encapsulado
        _unitOfWork.Inscripciones.Update(inscripcion);

        await _unitOfWork.CommitTransactionAsync();

        return MapToDto(inscripcion, true, "Inscripción aprobada exitosamente");
    }
    catch (Exception ex)
    {
        await _unitOfWork.RollbackTransactionAsync();
        return new InscripcionResponseDto
        {
            Exitosa = false,
            Mensaje = $"Error al aprobar la inscripción: {ex.Message}"
        };
    }
}
```

---

## Comparación: Aprobación vs Rechazo

| Característica | Aprobación | Rechazo |
|----------------|-----------|---------|
| **Estado inicial** | Pendiente | Pendiente |
| **Estado final** | Aprobada | Rechazada |
| **Parámetros adicionales** | Ninguno | Motivo (obligatorio) |
| **Propiedad `Activa`** | true | false |
| **Propiedad `MotivoRechazo`** | null | Se establece |
| **Siguiente acción posible** | Establecer calificación | Ninguna |

---

## Mejoras Potenciales

1. **Notificaciones:** Enviar email al estudiante al aprobar
2. **Auditoría:** Registrar quién aprobó la inscripción
3. **Validaciones adicionales:**
   - Verificar que aún haya cupos disponibles
   - Validar que el estudiante no exceda créditos permitidos
4. **Workflow:** Aprobación en múltiples niveles (coordinador → director)
5. **Logs:** Registrar cambios de estado en tabla de auditoría

---

## Ventajas del Diseño

1. **Encapsulamiento:** La lógica de cambio de estado está en la entidad
2. **Validación:** No se puede aprobar una inscripción en estado incorrecto
3. **Atomicidad:** Transacciones garantizan consistencia
4. **Trazabilidad:** Se registra fecha de actualización
5. **Mantenibilidad:** Lógica centralizada y fácil de modificar
