# Diagrama de Secuencia - Inscripción de Materias

## Descripción
Este diagrama modela el proceso completo de inscripción de un estudiante en una asignatura, incluyendo todas las validaciones y operaciones transaccionales.

## Diagrama (Formato Mermaid)

```mermaid
sequenceDiagram
    actor Estudiante
    participant Controller as UI/Controller
    participant Service as InscripcionService
    participant UoW as UnitOfWork
    participant EstRepo as EstudianteRepository
    participant AsigRepo as AsignaturaRepository
    participant InscRepo as InscripcionRepository
    participant DB as Base de Datos

    rect rgb(200, 220, 240)
    note right of Estudiante: INICIO DEL PROCESO
    Estudiante->>Controller: Solicita inscripción<br/>(EstudianteId, AsignaturaId)
    activate Controller
    Controller->>Service: InscribirEstudianteAsync(request)
    activate Service

    Service->>UoW: BeginTransactionAsync()
    activate UoW
    UoW-->>Service: Transaction iniciada
    deactivate UoW
    end

    rect rgb(240, 255, 240)
    note right of Service: VALIDACIÓN 1: ESTUDIANTE
    Service->>EstRepo: GetByIdAsync(estudianteId)
    activate EstRepo
    EstRepo->>DB: SELECT * FROM Personas<br/>WHERE Id = estudianteId
    activate DB
    DB-->>EstRepo: Datos del estudiante
    deactivate DB
    EstRepo-->>Service: Estudiante
    deactivate EstRepo

    alt Estudiante no encontrado o inactivo
        Service-->>Controller: Error: Estudiante inválido
        Controller-->>Estudiante: ❌ Mensaje de error
    else Estudiante válido
        note right of Service: ✓ Estudiante validado
    end
    end

    rect rgb(255, 250, 240)
    note right of Service: VALIDACIÓN 2: ASIGNATURA
    Service->>AsigRepo: GetByIdAsync(asignaturaId)
    activate AsigRepo
    AsigRepo->>DB: SELECT * FROM Asignaturas<br/>WHERE Id = asignaturaId
    activate DB
    DB-->>AsigRepo: Datos de la asignatura
    deactivate DB
    AsigRepo-->>Service: Asignatura
    deactivate AsigRepo

    alt Asignatura no encontrada o inactiva
        Service-->>Controller: Error: Asignatura inválida
        Controller-->>Estudiante: ❌ Mensaje de error
    else Asignatura válida
        note right of Service: ✓ Asignatura validada
    end
    end

    rect rgb(255, 240, 245)
    note right of Service: VALIDACIÓN 3: DUPLICADOS
    Service->>InscRepo: EstudianteInscritoEnAsignaturaAsync<br/>(estudianteId, asignaturaId)
    activate InscRepo
    InscRepo->>DB: SELECT COUNT(*) FROM Inscripciones<br/>WHERE EstudianteId = x<br/>AND AsignaturaId = y<br/>AND Activa = 1
    activate DB
    DB-->>InscRepo: Resultado
    deactivate DB
    InscRepo-->>Service: bool: YaInscrito
    deactivate InscRepo

    alt Ya está inscrito
        Service-->>Controller: Error: Inscripción duplicada
        Controller-->>Estudiante: ❌ Ya inscrito en esta materia
    else No está inscrito
        note right of Service: ✓ No hay duplicados
    end
    end

    rect rgb(240, 248, 255)
    note right of Service: VALIDACIÓN 4: CUPOS
    Service->>Service: asignatura.TieneCuposDisponibles()

    alt No hay cupos
        Service-->>Controller: Error: Cupo completo
        Controller-->>Estudiante: ❌ No hay cupos disponibles
    else Hay cupos disponibles
        note right of Service: ✓ Hay cupos disponibles
    end
    end

    rect rgb(250, 240, 255)
    note right of Service: VALIDACIÓN 5: CRÉDITOS
    Service->>InscRepo: GetInscripcionesActivasEstudianteAsync<br/>(estudianteId)
    activate InscRepo
    InscRepo->>DB: SELECT i.*, a.Creditos<br/>FROM Inscripciones i<br/>JOIN Asignaturas a<br/>WHERE i.EstudianteId = x<br/>AND i.Activa = 1
    activate DB
    DB-->>InscRepo: Lista de inscripciones activas
    deactivate DB
    InscRepo-->>Service: List<Inscripcion>
    deactivate InscRepo

    Service->>Service: Calcular créditos totales<br/>(actuales + nuevos)
    Service->>Service: estudiante.PuedeInscribirse<br/>(máx: 24 créditos)

    alt Excede límite de créditos
        Service-->>Controller: Error: Límite de créditos excedido
        Controller-->>Estudiante: ❌ Excede máximo de 24 créditos
    else Dentro del límite
        note right of Service: ✓ Créditos permitidos
    end
    end

    rect rgb(240, 255, 240)
    note right of Service: CREACIÓN Y PERSISTENCIA
    Service->>Service: new Inscripcion()<br/>Estado = Pendiente<br/>FechaInscripcion = Now

    Service->>InscRepo: AddAsync(inscripcion)
    activate InscRepo
    InscRepo-->>Service: void
    deactivate InscRepo

    Service->>UoW: SaveChangesAsync()
    activate UoW
    UoW->>DB: INSERT INTO Inscripciones<br/>(EstudianteId, AsignaturaId,<br/>FechaInscripcion, Estado, Activa)
    activate DB
    DB-->>UoW: Registro guardado (Id generado)
    deactivate DB
    UoW-->>Service: Cambios guardados
    deactivate UoW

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
    Service->>Service: PrepararResponseDto<br/>(inscripcion, estudiante, asignatura)
    Service-->>Controller: InscripcionResponseDto<br/>(Exitosa = true,<br/>Estado = Pendiente)
    deactivate Service
    Controller-->>Estudiante: ✅ Inscripción registrada<br/>(Pendiente de aprobación)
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
        Controller-->>Estudiante: ❌ Error en la inscripción
        deactivate Service
    end
    end
```

---

## Flujo del Proceso

### 1. **Inicio de la Solicitud**
- El estudiante solicita inscribirse en una asignatura a través de la interfaz de usuario
- El controller recibe la petición con `EstudianteId` y `AsignaturaId`
- Se invoca al servicio `InscripcionService.InscribirEstudianteAsync()`

### 2. **Inicio de Transacción**
- El servicio inicia una transacción de base de datos
- Esto garantiza atomicidad: todo se ejecuta o nada se ejecuta

### 3. **Validaciones (5 etapas)**

#### Validación 1: Estudiante
- Se verifica que el estudiante existe en la base de datos
- Se confirma que el estudiante está activo
- **Error posible:** "Estudiante no encontrado o inactivo"

#### Validación 2: Asignatura
- Se verifica que la asignatura existe
- Se confirma que la asignatura está activa
- **Error posible:** "Asignatura no encontrada o inactiva"

#### Validación 3: Duplicados
- Se verifica que el estudiante no esté ya inscrito en la misma asignatura
- Utiliza índice único compuesto en base de datos
- **Error posible:** "El estudiante ya está inscrito en esta asignatura"

#### Validación 4: Cupos Disponibles
- Se calcula: `CuposDisponibles = CupoMaximo - InscripcionesActivas`
- Se verifica que haya al menos un cupo disponible
- **Error posible:** "No hay cupos disponibles para esta asignatura"

#### Validación 5: Límite de Créditos
- Se obtienen todas las inscripciones activas del estudiante
- Se suman los créditos de las asignaturas actuales + créditos de la nueva asignatura
- Se verifica que no exceda 24 créditos
- **Error posible:** "El estudiante excede el límite de créditos permitidos (máximo 24)"

### 4. **Creación de la Inscripción**
Si todas las validaciones son exitosas:
- Se crea una nueva entidad `Inscripcion`
- Estado inicial: `Pendiente`
- Se registra la fecha actual
- Se marca como `Activa = true`

### 5. **Persistencia**
- Se agrega la inscripción al repositorio
- Se ejecuta `SaveChangesAsync()` para persistir en la base de datos
- Se genera el ID de la inscripción

### 6. **Confirmación**
- Se confirma la transacción (`COMMIT`)
- Se prepara el DTO de respuesta con toda la información
- Se retorna al controller y finalmente al estudiante

### 7. **Manejo de Errores**
Si ocurre cualquier error en el proceso:
- Se ejecuta `ROLLBACK` para revertir todos los cambios
- No se guarda ningún dato parcial
- Se retorna un mensaje de error detallado

---

## Estados de la Inscripción

La inscripción pasa por diferentes estados a lo largo de su ciclo de vida:

```
┌──────────┐
│ Creación │
└────┬─────┘
     │
     ▼
┌──────────┐      Acción: Aprobar        ┌──────────┐
│ Pendiente├─────────────────────────────►│ Aprobada │
└────┬─────┘                              └────┬─────┘
     │                                         │
     │ Acción: Rechazar                        │ Acción: Establecer
     │                                         │ Calificación Final
     ▼                                         ▼
┌──────────┐                             ┌────────────┐
│Rechazada │                             │ Completada │
└──────────┘                             └────────────┘

     Acción: Cancelar (desde Pendiente o Aprobada)
     │
     ▼
┌───────────┐
│ Cancelada │
└───────────┘
```

---

## Reglas de Negocio Implementadas

1. **Límite de Créditos:** Máximo 24 créditos por periodo
2. **Cupo Máximo:** Definido por asignatura, no puede excederse
3. **Unicidad:** Un estudiante no puede inscribirse dos veces en la misma asignatura activa
4. **Estado Activo:** Solo estudiantes y asignaturas activos pueden participar
5. **Estado Inicial:** Toda inscripción comienza en estado "Pendiente"
6. **Transaccionalidad:** Operaciones atómicas con rollback en caso de error

---

## Consultas SQL Generadas

### Validar Estudiante
```sql
SELECT * FROM Personas
WHERE Id = @estudianteId
AND TipoPersona = 'Estudiante'
AND Activo = 1
```

### Validar Asignatura
```sql
SELECT * FROM Asignaturas
WHERE Id = @asignaturaId
AND Activa = 1
```

### Verificar Inscripción Duplicada
```sql
SELECT COUNT(*) FROM Inscripciones
WHERE EstudianteId = @estudianteId
AND AsignaturaId = @asignaturaId
AND Activa = 1
```

### Obtener Inscripciones Activas del Estudiante
```sql
SELECT i.*, a.Creditos, a.Nombre
FROM Inscripciones i
INNER JOIN Asignaturas a ON i.AsignaturaId = a.Id
WHERE i.EstudianteId = @estudianteId
AND i.Activa = 1
```

### Insertar Nueva Inscripción
```sql
INSERT INTO Inscripciones
(EstudianteId, AsignaturaId, FechaInscripcion, Estado, Activa, Observaciones)
VALUES
(@estudianteId, @asignaturaId, GETDATE(), 'Pendiente', 1, @observaciones)
```

---

## Código Relacionado

- **Servicio:** `Application\Services\InscripcionService.cs`
- **Método:** `InscribirEstudianteAsync(InscripcionRequestDto request)`
- **Entidades:**
  - `Domain\Entities\Estudiante.cs`
  - `Domain\Entities\Asignatura.cs`
  - `Domain\Entities\Inscripcion.cs`
- **Repositorios:**
  - `Data\Repositories\EstudianteRepository.cs`
  - `Data\Repositories\AsignaturaRepository.cs`
  - `Data\Repositories\InscripcionRepository.cs`


---

## Notas Técnicas

- **Patrón de Diseño:** Repository + Unit of Work
- **Arquitectura:** Clean Architecture
- **ORM:** Entity Framework Core
- **Transacciones:** Manejo explícito con Begin/Commit/Rollback
- **Validación:** En múltiples capas (Entidad + Servicio)
- **DTOs:** Separación clara entre modelos de dominio y transferencia
