# Diagrama UML Inicial - Sistema de Gestión Académica (Estado Actual)

**Fecha**: 2024
**Versión**: 1.0 - Sistema Actual (Antes de aplicar patrones de diseño)

## Descripción

Este diagrama muestra la arquitectura actual del Sistema de Gestión Académica **ANTES** de aplicar los patrones de diseño propuestos. Se identifican los problemas de diseño que serán resueltos en la siguiente etapa.

---

## Diagrama UML Completo (Formato Mermaid)

```mermaid
classDiagram
    %% ============================================
    %% CAPA DE DOMINIO - ENTIDADES
    %% ============================================

    class Persona {
        <<abstract>>
        #int Id
        -string _nombre
        -string _apellido
        -string _email
        +string Nombre
        +string Apellido
        +string Email
        +string Documento
        +string Telefono
        +DateTime FechaRegistro
        +bool Activo
        +string NombreCompleto
        +ObtenerNombreCompleto() string
        +ObtenerRol()* string
    }

    class Estudiante {
        -string _matricula
        +string Matricula
        +string Carrera
        +int Semestre
        +decimal PromedioAcumulado
        +int CreditosAcumulados
        +ICollection~Inscripcion~ Inscripciones
        +string NombreCompletoConMatricula
        +ObtenerRol() string
        +ObtenerNombreCompleto() string
        +ActualizarPromedio(decimal) void
        +AgregarCreditos(int) void
        +PuedeInscribirse(int) bool
    }

    class Profesor {
        -string _numeroEmpleado
        -decimal _salario
        +string NumeroEmpleado
        +string Departamento
        +GradoAcademico GradoAcademico
        +string Especialidad
        +decimal Salario
        +int AñosExperiencia
        +ICollection~Asignatura~ Asignaturas
        +ObtenerRol() string
        +ObtenerNombreCompleto() string
        -ObtenerTitulo() string
        +EstablecerSalario(decimal) void
        +PuedeImpartirAsignatura(int) bool
        +CalcularCargaAcademica() int
    }

    class Asignatura {
        -string _codigo
        -string _nombre
        -int _creditos
        -int _cupoMaximo
        +int Id
        +string Codigo
        +string Nombre
        +string Descripcion
        +int Creditos
        +int HorasSemanales
        +int CupoMaximo
        +int? ProfesorId
        +Profesor Profesor
        +string Semestre
        +int Año
        +bool Activa
        +ICollection~Inscripcion~ Inscripciones
        +string Prerrequisitos
        +string NombreConCodigo
        +TieneCuposDisponibles() bool
        +ObtenerCuposDisponibles() int
        +ObtenerPorcentajeOcupacion() decimal
    }

    class Inscripcion {
        +int Id
        +int EstudianteId
        +Estudiante Estudiante
        +int AsignaturaId
        +Asignatura Asignatura
        +DateTime FechaInscripcion
        +EstadoInscripcion Estado
        +decimal? CalificacionFinal
        +bool Activa
        +DateTime? FechaActualizacion
        +string Observaciones
        +string MotivoRechazo
        +Aprobar() void
        +Rechazar(string) void
        +Cancelar(string) void
        +EstablecerCalificacionFinal(decimal) void
        +EstaAprobada(decimal) bool
    }

    class GradoAcademico {
        <<enumeration>>
        Licenciatura
        Maestria
        Doctorado
        Posdoctorado
    }

    class EstadoInscripcion {
        <<enumeration>>
        Pendiente
        Aprobada
        Rechazada
        Cancelada
        Completada
    }

    %% Relaciones de Herencia
    Persona <|-- Estudiante : herencia
    Persona <|-- Profesor : herencia

    %% Relaciones entre Entidades
    Estudiante "1" --> "*" Inscripcion : tiene
    Asignatura "1" --> "*" Inscripcion : tiene
    Profesor "1" --> "*" Asignatura : imparte
    Profesor --> GradoAcademico : usa
    Inscripcion --> EstadoInscripcion : tiene

    %% ============================================
    %% CAPA DE DOMINIO - INTERFACES DE REPOSITORIOS
    %% ============================================

    class IRepository~T~ {
        <<interface>>
        +GetByIdAsync(int) Task~T~
        +GetAllAsync() Task~IEnumerable~T~~
        +FindAsync(Expression) Task~IEnumerable~T~~
        +FindSingleAsync(Expression) Task~T~
        +AddAsync(T) Task~T~
        +AddRangeAsync(IEnumerable~T~) Task
        +Update(T) void
        +UpdateRange(IEnumerable~T~) void
        +Remove(T) void
        +RemoveRange(IEnumerable~T~) void
        +CountAsync(Expression) Task~int~
        +AnyAsync(Expression) Task~bool~
        +GetPagedAsync(int, int) Task~IEnumerable~T~~
    }

    class IEstudianteRepository {
        <<interface>>
        +GetWithInscripcionesAsync(int) Task~Estudiante~
        +GetByMatriculaAsync(string) Task~Estudiante~
        +GetByCarreraAsync(string) Task~IEnumerable~Estudiante~~
    }

    class IProfesorRepository {
        <<interface>>
        +GetWithAsignaturasAsync(int) Task~Profesor~
        +GetByNumeroEmpleadoAsync(string) Task~Profesor~
        +GetByDepartamentoAsync(string) Task~IEnumerable~Profesor~~
    }

    class IAsignaturaRepository {
        <<interface>>
        +GetWithInscripcionesAsync(int) Task~Asignatura~
        +GetActivasAsync() Task~IEnumerable~Asignatura~~
        +GetByProfesorAsync(int) Task~IEnumerable~Asignatura~~
    }

    class IInscripcionRepository {
        <<interface>>
        +GetInscripcionCompletaAsync(int) Task~Inscripcion~
        +GetByEstadoAsync(EstadoInscripcion) Task~IEnumerable~Inscripcion~~
        +EstudianteInscritoEnAsignaturaAsync(int, int) Task~bool~
        +GetInscripcionesActivasEstudianteAsync(int) Task~IEnumerable~Inscripcion~~
        +GetHistorialAcademicoAsync(int) Task~IEnumerable~Inscripcion~~
    }

    class IUnitOfWork {
        <<interface>>
        +IEstudianteRepository Estudiantes
        +IProfesorRepository Profesores
        +IAsignaturaRepository Asignaturas
        +IInscripcionRepository Inscripciones
        +SaveChangesAsync() Task~int~
        +BeginTransactionAsync() Task
        +CommitTransactionAsync() Task
        +RollbackTransactionAsync() Task
        +Dispose() void
    }

    %% Relaciones de herencia de interfaces
    IRepository~T~ <|-- IEstudianteRepository
    IRepository~T~ <|-- IProfesorRepository
    IRepository~T~ <|-- IAsignaturaRepository
    IRepository~T~ <|-- IInscripcionRepository

    %% IUnitOfWork usa las interfaces
    IUnitOfWork --> IEstudianteRepository : usa
    IUnitOfWork --> IProfesorRepository : usa
    IUnitOfWork --> IAsignaturaRepository : usa
    IUnitOfWork --> IInscripcionRepository : usa

    %% ============================================
    %% CAPA DE DATOS - IMPLEMENTACIONES
    %% ============================================

    class Repository~T~ {
        #AcademicDbContext _context
        #DbSet~T~ _dbSet
        +Repository(AcademicDbContext)
        +GetByIdAsync(int) Task~T~
        +GetAllAsync() Task~IEnumerable~T~~
        +FindAsync(Expression) Task~IEnumerable~T~~
        +AddAsync(T) Task~T~
        +Update(T) void
        +Remove(T) void
        ... otros métodos
    }

    class EstudianteRepository {
        +EstudianteRepository(AcademicDbContext)
        +GetWithInscripcionesAsync(int) Task~Estudiante~
        +GetByMatriculaAsync(string) Task~Estudiante~
        +GetByCarreraAsync(string) Task~IEnumerable~Estudiante~~
    }

    class ProfesorRepository {
        +ProfesorRepository(AcademicDbContext)
        +GetWithAsignaturasAsync(int) Task~Profesor~
        +GetByNumeroEmpleadoAsync(string) Task~Profesor~
        +GetByDepartamentoAsync(string) Task~IEnumerable~Profesor~~
    }

    class AsignaturaRepository {
        +AsignaturaRepository(AcademicDbContext)
        +GetWithInscripcionesAsync(int) Task~Asignatura~
        +GetActivasAsync() Task~IEnumerable~Asignatura~~
        +GetByProfesorAsync(int) Task~IEnumerable~Asignatura~~
    }

    class InscripcionRepository {
        +InscripcionRepository(AcademicDbContext)
        +GetInscripcionCompletaAsync(int) Task~Inscripcion~
        +GetByEstadoAsync(EstadoInscripcion) Task~IEnumerable~Inscripcion~~
        +EstudianteInscritoEnAsignaturaAsync(int, int) Task~bool~
        +GetInscripcionesActivasEstudianteAsync(int) Task~IEnumerable~Inscripcion~~
        +GetHistorialAcademicoAsync(int) Task~IEnumerable~Inscripcion~~
    }

    class UnitOfWork {
        -AcademicDbContext _context
        -IDbContextTransaction _transaction
        -IEstudianteRepository _estudianteRepository
        -IProfesorRepository _profesorRepository
        -IAsignaturaRepository _asignaturaRepository
        -IInscripcionRepository _inscripcionRepository
        +UnitOfWork(AcademicDbContext)
        +IEstudianteRepository Estudiantes
        +IProfesorRepository Profesores
        +IAsignaturaRepository Asignaturas
        +IInscripcionRepository Inscripciones
        +SaveChangesAsync() Task~int~
        +BeginTransactionAsync() Task
        +CommitTransactionAsync() Task
        +RollbackTransactionAsync() Task
        +Dispose() void
    }

    class AcademicDbContext {
        +DbSet~Estudiante~ Estudiantes
        +DbSet~Profesor~ Profesores
        +DbSet~Asignatura~ Asignaturas
        +DbSet~Inscripcion~ Inscripciones
        +OnModelCreating(ModelBuilder) void
    }

    %% Implementaciones de interfaces
    IRepository~T~ <|.. Repository~T~ : implementa
    IEstudianteRepository <|.. EstudianteRepository : implementa
    IProfesorRepository <|.. ProfesorRepository : implementa
    IAsignaturaRepository <|.. AsignaturaRepository : implementa
    IInscripcionRepository <|.. InscripcionRepository : implementa
    IUnitOfWork <|.. UnitOfWork : implementa

    %% Herencia de Repository
    Repository~T~ <|-- EstudianteRepository : herencia
    Repository~T~ <|-- ProfesorRepository : herencia
    Repository~T~ <|-- AsignaturaRepository : herencia
    Repository~T~ <|-- InscripcionRepository : herencia

    %% Dependencias con DbContext
    Repository~T~ --> AcademicDbContext : usa
    UnitOfWork --> AcademicDbContext : usa
    UnitOfWork ..> EstudianteRepository : crea
    UnitOfWork ..> ProfesorRepository : crea
    UnitOfWork ..> AsignaturaRepository : crea
    UnitOfWork ..> InscripcionRepository : crea

    %% ============================================
    %% CAPA DE APLICACIÓN
    %% ============================================

    class IInscripcionService {
        <<interface>>
        +InscribirEstudianteAsync(InscripcionRequestDto) Task~InscripcionResponseDto~
        +AprobarInscripcionAsync(int) Task~InscripcionResponseDto~
        +RechazarInscripcionAsync(int, string) Task~InscripcionResponseDto~
        +CancelarInscripcionAsync(int, string) Task~InscripcionResponseDto~
        +ObtenerInscripcionesActivasAsync(int) Task~IEnumerable~InscripcionResponseDto~~
        +ObtenerHistorialAcademicoAsync(int) Task~IEnumerable~InscripcionResponseDto~~
    }

    class InscripcionService {
        -IUnitOfWork _unitOfWork
        +InscripcionService(IUnitOfWork)
        +InscribirEstudianteAsync(InscripcionRequestDto) Task~InscripcionResponseDto~
        +AprobarInscripcionAsync(int) Task~InscripcionResponseDto~
        +RechazarInscripcionAsync(int, string) Task~InscripcionResponseDto~
        +CancelarInscripcionAsync(int, string) Task~InscripcionResponseDto~
        +ObtenerInscripcionesActivasAsync(int) Task~IEnumerable~InscripcionResponseDto~~
        +ObtenerHistorialAcademicoAsync(int) Task~IEnumerable~InscripcionResponseDto~~
        -MapToDto(Inscripcion, bool, string) InscripcionResponseDto
    }

    class InscripcionRequestDto {
        +int EstudianteId
        +int AsignaturaId
        +string Observaciones
    }

    class InscripcionResponseDto {
        +int Id
        +bool Exitosa
        +string Mensaje
        +string EstadoInscripcion
        +DateTime FechaInscripcion
        +EstudianteDto Estudiante
        +AsignaturaDto Asignatura
    }

    class EstudianteDto {
        +int Id
        +string Matricula
        +string NombreCompleto
        +string Carrera
        +int Semestre
    }

    class AsignaturaDto {
        +int Id
        +string Codigo
        +string Nombre
        +int Creditos
        +int CuposDisponibles
        +string NombreProfesor
    }

    %% Relaciones de la capa de aplicación
    IInscripcionService <|.. InscripcionService : implementa
    InscripcionService --> IUnitOfWork : usa
    InscripcionService ..> InscripcionRequestDto : usa
    InscripcionService ..> InscripcionResponseDto : crea
    InscripcionService ..> Inscripcion : crea directamente ⚠️
    InscripcionResponseDto --> EstudianteDto : contiene
    InscripcionResponseDto --> AsignaturaDto : contiene

    %% ============================================
    %% CAPA DE PRESENTACIÓN - CONTROLADORES
    %% ============================================

    class InscripcionesController {
        -IInscripcionService _inscripcionService
        -IUnitOfWork _unitOfWork
        -ILogger~InscripcionesController~ _logger
        +InscripcionesController(IInscripcionService, IUnitOfWork, ILogger)
        +Index(string) Task~IActionResult~
        +Details(int) Task~IActionResult~
        +Create() Task~IActionResult~
        +Create(InscripcionRequestDto) Task~IActionResult~
        +Aprobar(int) Task~IActionResult~
        +Rechazar(int) Task~IActionResult~
        +RechazarConfirmed(int, string) Task~IActionResult~
        +Cancelar(int) Task~IActionResult~
        +CancelarConfirmed(int, string) Task~IActionResult~
        +EstablecerCalificacion(int) Task~IActionResult~
        +EstablecerCalificacionConfirmed(int, decimal) Task~IActionResult~
        -CargarEstudiantesYAsignaturas(int?, int?) Task
    }

    class EstudiantesController {
        -IUnitOfWork _unitOfWork
        -ILogger _logger
        +Index() Task~IActionResult~
        +Details(int) Task~IActionResult~
        +Create() IActionResult
        +Create(Estudiante) Task~IActionResult~
        +Edit(int) Task~IActionResult~
        +Edit(int, Estudiante) Task~IActionResult~
        +Delete(int) Task~IActionResult~
        +DeleteConfirmed(int) Task~IActionResult~
    }

    class ProfesoresController {
        -IUnitOfWork _unitOfWork
        -ILogger _logger
        +Index() Task~IActionResult~
        +Details(int) Task~IActionResult~
        +Create() IActionResult
        +Create(Profesor) Task~IActionResult~
        +Edit(int) Task~IActionResult~
        +Edit(int, Profesor) Task~IActionResult~
        +Delete(int) Task~IActionResult~
        +DeleteConfirmed(int) Task~IActionResult~
    }

    class AsignaturasController {
        -IUnitOfWork _unitOfWork
        -ILogger _logger
        +Index() Task~IActionResult~
        +Details(int) Task~IActionResult~
        +Create() Task~IActionResult~
        +Create(Asignatura) Task~IActionResult~
        +Edit(int) Task~IActionResult~
        +Edit(int, Asignatura) Task~IActionResult~
        +Delete(int) Task~IActionResult~
        +DeleteConfirmed(int) Task~IActionResult~
    }

    %% Relaciones de controladores
    InscripcionesController --> IInscripcionService : usa
    InscripcionesController --> IUnitOfWork : usa ⚠️
    EstudiantesController --> IUnitOfWork : usa
    ProfesoresController --> IUnitOfWork : usa
    AsignaturasController --> IUnitOfWork : usa

    %% ============================================
    %% NOTAS Y PROBLEMAS IDENTIFICADOS
    %% ============================================

    note for InscripcionService "⚠️ PROBLEMA 1: Creación directa\nde objetos con 'new Inscripcion()'\nsin Factory Pattern"

    note for InscripcionService "⚠️ PROBLEMA 2: Método MapToDto\nrepetido - Sin Adapter Pattern"

    note for InscripcionService "⚠️ PROBLEMA 3: Validaciones\ndispersas en InscribirEstudianteAsync\nSin Strategy Pattern"

    note for InscripcionesController "⚠️ PROBLEMA 4: Acoplamiento\nexcesivo - depende de múltiples\nabstracciones directamente"

    note for UnitOfWork "⚠️ PROBLEMA 5: Patrón repetitivo\nde transacciones try-catch"
```

---

## Leyenda de Símbolos

| Símbolo | Significado |
|---------|-------------|
| `<<abstract>>` | Clase abstracta |
| `<<interface>>` | Interfaz |
| `<<enumeration>>` | Enumeración |
| `+` | Público |
| `-` | Privado |
| `#` | Protegido |
| `*` | Método abstracto |
| `⚠️` | Problema de diseño identificado |

---

## Problemas Identificados en el Diagrama

### 🔴 Problema 1: Creación Directa de Objetos
- **Ubicación**: `InscripcionService.InscribirEstudianteAsync()` línea 114
- **Código**: `new Inscripcion { ... }`
- **Impacto**: Acoplamiento fuerte, dificulta testing

### 🔴 Problema 2: Mapeo Manual Repetido
- **Ubicación**: `InscripcionService.MapToDto()` línea 284
- **Código**: Mapeo manual de 25+ líneas
- **Impacto**: Código duplicado, violación DRY

### 🔴 Problema 3: Validaciones Dispersas
- **Ubicación**: `InscripcionService.InscribirEstudianteAsync()`
- **Código**: 5 bloques de validación inline
- **Impacto**: Método largo (165 líneas), violación SRP

### 🔴 Problema 4: Acoplamiento en Controladores
- **Ubicación**: `InscripcionesController`
- **Código**: Depende de `IInscripcionService` + `IUnitOfWork`
- **Impacto**: Violación del principio de mínimo conocimiento

### 🔴 Problema 5: Transacciones Repetidas
- **Ubicación**: Múltiples métodos en `InscripcionService`
- **Código**: Patrón try-catch con BeginTransaction/Commit/Rollback
- **Impacto**: Código duplicado en 4+ métodos

---

## Métricas del Sistema Actual

| Métrica | Valor |
|---------|-------|
| Total de Clases | 27 |
| Interfaces | 6 |
| Clases Concretas | 19 |
| Enumeraciones | 2 |
| Líneas más largas | InscripcionService.InscribirEstudianteAsync (165 líneas) |
| Nivel de acoplamiento | Alto (⚠️) |
| Violaciones SOLID | 7 identificadas |
| Patrones implementados | Repository, UnitOfWork, DI |
| **Patrones faltantes** | **Factory, Adapter, Strategy** |

---

## Conclusión

El sistema actual tiene una **arquitectura limpia** con buena separación de capas, pero presenta **problemas de diseño** que dificultan:

1. ✅ **Extensibilidad**: Difícil agregar nuevas validaciones o reglas
2. ✅ **Mantenibilidad**: Código duplicado en múltiples lugares
3. ✅ **Testabilidad**: Acoplamiento fuerte con implementaciones concretas
4. ✅ **Escalabilidad**: Falta de abstracciones para comportamientos variables

**Próximos pasos**: Implementar los 3 patrones de diseño identificados para resolver estos problemas.

---

**Documento generado para**: Proyecto Académico - Aplicación de Patrones de Diseño
**Autor**: Análisis del Sistema
**Versión**: 1.0 - Estado Inicial
