# Diagrama de Secuencia - Asignación de Calificaciones

## Descripción
Este diagrama modela el proceso de asignación de calificación final a una inscripción, marcándola como completada al finalizar el período académico.

## Diagrama de Secuencia (Formato Mermaid)

```mermaid
sequenceDiagram
    actor Profesor
    participant Controller as InscripcionesController
    participant InscRepo as InscripcionRepository
    participant UoW as UnitOfWork
    participant Inscripcion as Entidad Inscripcion
    participant Estudiante as Entidad Estudiante
    participant DB as Base de Datos

    rect rgb(200, 220, 240)
    note right of Profesor: INICIO DEL PROCESO
    Profesor->>Controller: GET EstablecerCalificacion(inscripcionId)
    activate Controller

    Controller->>InscRepo: GetInscripcionCompletaAsync(inscripcionId)
    activate InscRepo
    InscRepo->>DB: SELECT i.*, e.*, a.*<br/>FROM Inscripciones i<br/>JOIN Estudiantes e<br/>JOIN Asignaturas a<br/>WHERE i.Id = inscripcionId
    activate DB
    DB-->>InscRepo: Datos completos
    deactivate DB
    InscRepo-->>Controller: Inscripcion
    deactivate InscRepo

    Controller-->>Profesor: Vista con formulario<br/>de calificación
    deactivate Controller
    end

    rect rgb(240, 255, 240)
    note right of Profesor: ENVÍO DE CALIFICACIÓN
    Profesor->>Controller: POST EstablecerCalificacion<br/>(inscripcionId, calificacionFinal)
    activate Controller
    end

    rect rgb(255, 250, 240)
    note right of Controller: VALIDACIÓN: OBTENER INSCRIPCIÓN
    Controller->>InscRepo: GetByIdAsync(inscripcionId)
    activate InscRepo
    InscRepo->>DB: SELECT * FROM Inscripciones<br/>WHERE Id = inscripcionId
    activate DB
    DB-->>InscRepo: Inscripcion
    deactivate DB
    InscRepo-->>Controller: Inscripcion
    deactivate InscRepo

    alt Inscripción no encontrada
        Controller-->>Profesor: ❌ Inscripción no encontrada
    else Inscripción encontrada
        note right of Controller: ✓ Inscripción encontrada
    end
    end

    rect rgb(255, 240, 245)
    note right of Controller: VALIDACIÓN Y CAMBIO DE ESTADO
    Controller->>Inscripcion: EstablecerCalificacionFinal(calificacionFinal)
    activate Inscripcion

    Inscripcion->>Inscripcion: Validar Estado == Aprobada

    alt Estado no es Aprobada
        Inscripcion-->>Controller: Exception: Solo se puede calificar<br/>inscripción aprobada
        Controller-->>Profesor: ❌ Estado inválido
    else Estado es Aprobada
        note right of Inscripcion: ✓ Estado válido

        Inscripcion->>Inscripcion: Validar calificación<br/>(0 <= calif <= 10)

        alt Calificación inválida
            Inscripcion-->>Controller: Exception: Calificación debe<br/>estar entre 0 y 10
            Controller-->>Profesor: ❌ Calificación inválida
        else Calificación válida
            note right of Inscripcion: ✓ Calificación válida

            Inscripcion->>Inscripcion: CalificacionFinal = calificacion
            Inscripcion->>Inscripcion: Estado = Completada
            Inscripcion->>Inscripcion: FechaActualizacion = DateTime.UtcNow
            Inscripcion-->>Controller: Calificación establecida
            deactivate Inscripcion
        end
    end
    end

    rect rgb(240, 248, 255)
    note right of Controller: PERSISTENCIA
    Controller->>InscRepo: Update(inscripcion)
    activate InscRepo
    InscRepo-->>Controller: Marcada para actualización
    deactivate InscRepo

    Controller->>UoW: SaveChangesAsync()
    activate UoW
    UoW->>DB: UPDATE Inscripciones<br/>SET CalificacionFinal = @calif,<br/>    Estado = 'Completada',<br/>    FechaActualizacion = @fecha<br/>WHERE Id = @inscripcionId
    activate DB
    DB-->>UoW: Registro actualizado
    deactivate DB
    UoW-->>Controller: Cambios guardados
    deactivate UoW
    end

    rect rgb(250, 240, 255)
    note right of Controller: ACTUALIZACIÓN DEL ESTUDIANTE (Opcional)
    opt Actualizar promedio del estudiante
        Controller->>Estudiante: Recalcular promedio acumulado
        activate Estudiante
        Estudiante->>Estudiante: Calcular nuevo promedio<br/>con todas las calificaciones
        Estudiante->>Estudiante: ActualizarPromedio(nuevoPromedio)

        Controller->>UoW: SaveChangesAsync()
        activate UoW
        UoW->>DB: UPDATE Estudiantes<br/>SET PromedioAcumulado = @promedio<br/>WHERE Id = @estudianteId
        activate DB
        DB-->>UoW: Actualizado
        deactivate DB
        UoW-->>Controller: void
        deactivate UoW
        deactivate Estudiante
    end
    end

    rect rgb(220, 255, 220)
    note right of Controller: RESPUESTA EXITOSA
    Controller->>Controller: TempData["Success"] = <br/>"Calificación registrada"
    Controller-->>Profesor: ✅ Calificación {calif:F2}<br/>registrada exitosamente
    deactivate Controller
    end

    rect rgb(255, 230, 230)
    note right of Controller: MANEJO DE ERRORES
    opt En caso de error (Exception)
        activate Controller
        Controller->>Controller: Log error
        Controller->>Controller: TempData["Error"] = mensaje
        Controller-->>Profesor: ❌ Error al establecer<br/>calificación
        deactivate Controller
    end
    end
```

---

## Diagrama de Secuencia (Formato PlantUML)

```plantuml
@startuml AsignacionCalificaciones_DiagramaSecuencia
title Diagrama de Secuencia - Asignación de Calificaciones

actor "Profesor" as profesor
participant "InscripcionesController" as controller
participant "InscripcionRepository" as inscRepo
participant "UnitOfWork" as uow
participant "Inscripcion (Entidad)" as inscripcion
participant "Base de Datos" as db

== Solicitud de Vista para Calificar ==

profesor -> controller: GET EstablecerCalificacion(inscripcionId)
activate controller

controller -> inscRepo: GetInscripcionCompletaAsync(inscripcionId)
activate inscRepo
inscRepo -> db: SELECT i.*, e.*, a.*\nFROM Inscripciones i\nJOIN Estudiantes e\nJOIN Asignaturas a\nWHERE i.Id = inscripcionId
activate db
db --> inscRepo: Datos completos
deactivate db
inscRepo --> controller: Inscripcion
deactivate inscRepo

controller --> profesor: Vista con formulario\nde calificación
deactivate controller

== Envío de Calificación ==

profesor -> controller: POST EstablecerCalificacion\n(inscripcionId, calificacionFinal)
activate controller

controller -> inscRepo: GetByIdAsync(inscripcionId)
activate inscRepo
inscRepo -> db: SELECT * FROM Inscripciones\nWHERE Id = inscripcionId
activate db
db --> inscRepo: Inscripcion
deactivate db
inscRepo --> controller: Inscripcion
deactivate inscRepo

alt Inscripción no encontrada
    controller --> profesor: Error: Inscripción no encontrada
    [<-- controller: Return
else Inscripción encontrada

    controller -> inscripcion: EstablecerCalificacionFinal(calificacionFinal)
    activate inscripcion

    inscripcion -> inscripcion: Validar Estado == Aprobada

    alt Estado no es Aprobada
        inscripcion --> controller: Exception: Solo se puede calificar\ninscripción aprobada
        controller --> profesor: Mensaje de error
        [<-- controller: Return
    else Estado es Aprobada

        inscripcion -> inscripcion: Validar rango\n(0 <= calificacion <= 10)

        alt Calificación fuera de rango
            inscripcion --> controller: Exception: Calificación debe\nestar entre 0 y 10
            controller --> profesor: Mensaje de error
            [<-- controller: Return
        else Calificación válida

            inscripcion -> inscripcion: CalificacionFinal = calificacion
            inscripcion -> inscripcion: Estado = Completada
            inscripcion -> inscripcion: FechaActualizacion = Now
            inscripcion --> controller: void
            deactivate inscripcion

            ' Persistir cambios
            controller -> inscRepo: Update(inscripcion)
            activate inscRepo
            inscRepo --> controller: void
            deactivate inscRepo

            controller -> uow: SaveChangesAsync()
            activate uow
            uow -> db: UPDATE Inscripciones\nSET CalificacionFinal = @calif,\n    Estado = 'Completada',\n    FechaActualizacion = @fecha\nWHERE Id = @inscripcionId
            activate db
            db --> uow: Registro actualizado
            deactivate db
            uow --> controller: void
            deactivate uow

            ' Respuesta exitosa
            controller -> controller: TempData["Success"] = mensaje
            controller --> profesor: Confirmación: Calificación\nregistrada exitosamente
            deactivate controller
        end
    end
end

== Manejo de Errores ==

opt En caso de error
    controller -> controller: Log error
    controller -> controller: TempData["Error"]
    controller --> profesor: Mensaje de error
end

@enduml
```

---

## Flujo del Proceso

### 1. **Solicitud de Vista**
- El profesor accede a la lista de inscripciones de su asignatura
- Selecciona una inscripción aprobada para calificar
- Se muestra un formulario con el nombre del estudiante y la asignatura

### 2. **Envío de Calificación**
- El profesor ingresa la calificación (0-10)
- Envía el formulario con POST
- El controller recibe `inscripcionId` y `calificacionFinal`

### 3. **Validaciones**

#### Validación 1: Existencia de la Inscripción
- Se obtiene la inscripción por ID
- **Error posible:** "Inscripción no encontrada"

#### Validación 2: Estado de la Inscripción
- Se verifica que el estado sea "Aprobada"
- Solo inscripciones aprobadas pueden ser calificadas
- **Error posible:** "Solo se puede calificar una inscripción aprobada"

#### Validación 3: Rango de Calificación
- Se valida que la calificación esté entre 0 y 10
- **Error posible:** "La calificación debe estar entre 0 y 10"

### 4. **Establecimiento de Calificación**
Si todas las validaciones pasan:
- Se establece la `CalificacionFinal`
- Se cambia el estado a `Completada`
- Se actualiza la `FechaActualizacion`

### 5. **Persistencia**
- Se marca la entidad como modificada
- Se ejecuta `SaveChangesAsync()`
- Se actualiza el registro en la base de datos

### 6. **Actualización del Promedio (Opcional)**
- Se puede recalcular el promedio acumulado del estudiante
- Se consideran todas las inscripciones completadas
- Se actualiza el campo `PromedioAcumulado`

### 7. **Respuesta al Usuario**
- Se establece mensaje de éxito
- Se redirige a la vista de detalles
- El profesor ve la calificación registrada

---

## Estados de la Inscripción

```
┌──────────┐
│ Pendiente│
└────┬─────┘
     │
     │ Acción: Aprobar()
     │
     ▼
┌──────────┐
│ Aprobada │ ◄─── Estado requerido para calificar
└────┬─────┘
     │
     │ Acción: EstablecerCalificacionFinal(decimal)
     │
     ▼
┌────────────┐
│ Completada │ ◄─── Estado final
└────────────┘
     │
     └─► CalificacionFinal tiene valor (0-10)
```

---

## Reglas de Negocio

1. **Estado Requerido:** Solo inscripciones "Aprobadas" pueden ser calificadas
2. **Rango de Calificación:** Entre 0 y 10 (inclusive)
3. **Estado Final:** Al calificar, el estado cambia a "Completada"
4. **Inmutabilidad:** Una vez completada, no se puede cambiar el estado (protección)
5. **Calificación Aprobatoria:** Por defecto, 6.0 o superior se considera aprobado

---

## Consultas SQL Generadas

### Obtener Inscripción para Calificar
```sql
SELECT i.*,
       e.Id, e.Nombre, e.Apellido, e.Matricula,
       a.Id, a.Codigo, a.Nombre
FROM Inscripciones i
INNER JOIN Estudiantes e ON i.EstudianteId = e.Id
INNER JOIN Asignaturas a ON i.AsignaturaId = a.Id
WHERE i.Id = @inscripcionId
```

### Actualizar Calificación
```sql
UPDATE Inscripciones
SET CalificacionFinal = @calificacion,
    Estado = 'Completada',
    FechaActualizacion = GETDATE()
WHERE Id = @inscripcionId
```

### Recalcular Promedio del Estudiante (Opcional)
```sql
SELECT AVG(CalificacionFinal) as PromedioActual
FROM Inscripciones
WHERE EstudianteId = @estudianteId
  AND Estado = 'Completada'
  AND CalificacionFinal IS NOT NULL
```

```sql
UPDATE Estudiantes
SET PromedioAcumulado = @nuevoPromedio
WHERE Id = @estudianteId
```

---

## Código Relacionado

- **Controller:** `Controllers\InscripcionesController.cs`
  - Método GET: `EstablecerCalificacion`
  - Método POST: `EstablecerCalificacionConfirmed`
- **Entidad:** `Domain\Entities\Inscripcion.cs`
  - Método: `EstablecerCalificacionFinal`
  - Método: `EstaAprobada`
- **Repositorio:** `Data\Repositories\InscripcionRepository.cs`

### Código del Método en la Entidad

```csharp
// Domain/Entities/Inscripcion.cs
public void EstablecerCalificacionFinal(decimal calificacion)
{
    if (Estado != EstadoInscripcion.Aprobada)
        throw new InvalidOperationException(
            "Solo se puede calificar una inscripción aprobada");

    if (calificacion < 0 || calificacion > 10)
        throw new ArgumentException(
            "La calificación debe estar entre 0 y 10");

    CalificacionFinal = calificacion;
    Estado = EstadoInscripcion.Completada;
    FechaActualizacion = DateTime.UtcNow;
}

public bool EstaAprobada(decimal calificacionMinima = 6.0m)
{
    return CalificacionFinal.HasValue &&
           CalificacionFinal.Value >= calificacionMinima;
}
```

### Código del Controller

```csharp
// Controllers/InscripcionesController.cs
[HttpPost, ActionName("EstablecerCalificacion")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> EstablecerCalificacionConfirmed(
    int id,
    decimal calificacionFinal)
{
    try
    {
        var inscripcion = await _unitOfWork.Inscripciones.GetByIdAsync(id);
        if (inscripcion == null)
        {
            TempData["Error"] = "Inscripción no encontrada";
            return RedirectToAction(nameof(Index));
        }

        inscripcion.EstablecerCalificacionFinal(calificacionFinal);
        _unitOfWork.Inscripciones.Update(inscripcion);
        await _unitOfWork.SaveChangesAsync();

        TempData["Success"] = $"Calificación {calificacionFinal:F2} registrada exitosamente";
        return RedirectToAction(nameof(Details), new { id });
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al establecer calificación para inscripción {Id}", id);
        TempData["Error"] = "Error al establecer la calificación";
        return RedirectToAction(nameof(Index));
    }
}
```

---

## Ejemplo de Uso

### Escenario: Calificar estudiante al final del semestre

1. **Estudiante:** Juan Pérez (MAT-2024001)
2. **Asignatura:** PROG-101 Programación I
3. **Estado inicial:** Aprobada
4. **Calificación ingresada:** 8.5

**Resultado:**
- `CalificacionFinal` = 8.5
- `Estado` = Completada
- `FechaActualizacion` = 2024-12-15 14:30:00
- Método `EstaAprobada()` retorna `true` (8.5 >= 6.0)

---

## Comparación de Operaciones

| Operación | Aprobar | Rechazar | Calificar |
|-----------|---------|----------|-----------|
| **Estado inicial** | Pendiente | Pendiente | Aprobada |
| **Estado final** | Aprobada | Rechazada | Completada |
| **Requiere motivo** | No | Sí | No |
| **Establece calificación** | No | No | Sí |
| **Cambia `Activa`** | No | Sí (false) | No |
| **Es reversible** | No* | No | No* |

*En diseño actual. Podría implementarse funcionalidad de edición si se requiere.

---

## Mejoras Potenciales

1. **Validación de Autorización:**
   - Verificar que el profesor esté asignado a la asignatura
   - Implementar permisos para administradores

2. **Edición de Calificaciones:**
   - Permitir modificar calificación antes de cierre de período
   - Registrar historial de cambios (auditoría)

3. **Notificaciones:**
   - Enviar email al estudiante con la calificación
   - Generar certificado o constancia

4. **Cálculo Automático:**
   - Actualizar promedio acumulado del estudiante
   - Sumar créditos al completar asignatura
   - Verificar avance curricular

5. **Validaciones de Negocio:**
   - Verificar fechas de período académico
   - Validar que el período de calificaciones esté abierto

6. **Reportes:**
   - Generar acta de calificaciones por asignatura
   - Estadísticas de rendimiento académico

---

## Ventajas del Diseño

1. **Encapsulamiento:** Validaciones dentro de la entidad
2. **Inmutabilidad:** Estados finales protegidos
3. **Validación:** Múltiples capas de verificación
4. **Trazabilidad:** Registro de fecha de actualización
5. **Simplicidad:** Proceso directo y claro
6. **Mantenibilidad:** Fácil agregar lógica adicional
