# ETAPA 1 - ANÁLISIS DEL SISTEMA

**Proyecto**: Aplicación de Patrones de Diseño, Refactorización y Pruebas Unitarias
**Sistema**: Sistema de Gestión Académica
**Fecha**: 2024
**Estado**: ✅ COMPLETADO

---

## 📋 Índice

1. [Resumen Ejecutivo](#resumen-ejecutivo)
2. [Estructura del Sistema Actual](#estructura-del-sistema-actual)
3. [Problemas de Diseño Identificados](#problemas-de-diseño-identificados)
4. [Análisis de Violaciones SOLID](#análisis-de-violaciones-solid)
5. [Métricas del Sistema](#métricas-del-sistema)
6. [Diagramas UML](#diagramas-uml)
7. [Recomendaciones](#recomendaciones)

---

## 📊 Resumen Ejecutivo

### Estado Actual
El Sistema de Gestión Académica presenta una arquitectura **Clean Architecture** bien estructurada con separación clara de responsabilidades en capas:
- ✅ **Domain Layer**: Entidades con buena encapsulación y herencia
- ✅ **Application Layer**: Servicios con lógica de negocio
- ✅ **Data Layer**: Repositorios con patrón Repository y Unit of Work
- ✅ **Presentation Layer**: Controladores MVC

### Patrones Implementados
- ✅ **Repository Pattern**: Abstracción de acceso a datos
- ✅ **Unit of Work Pattern**: Coordinación de transacciones
- ✅ **Dependency Injection**: Inversión de control

### Problemas Principales
Sin embargo, se identificaron **7 problemas críticos de diseño** que afectan:
- ❌ Extensibilidad
- ❌ Mantenibilidad
- ❌ Testabilidad
- ❌ Acoplamiento

---

## 🏗️ Estructura del Sistema Actual

### Arquitectura en Capas

```
┌─────────────────────────────────────────────────┐
│        PRESENTATION LAYER (Controllers)         │
│  ┌─────────────┬──────────────┬───────────────┐ │
│  │ Estudiantes │  Profesores  │  Inscripciones│ │
│  │ Controller  │  Controller  │   Controller  │ │
│  └─────────────┴──────────────┴───────────────┘ │
└────────────────────┬────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────┐
│       APPLICATION LAYER (Services/DTOs)         │
│  ┌──────────────────────────────────────────┐   │
│  │      InscripcionService                  │   │
│  │  • InscribirEstudianteAsync()           │   │
│  │  • AprobarInscripcionAsync()            │   │
│  │  • MapToDto() ⚠️ PROBLEMA 2              │   │
│  └──────────────────────────────────────────┘   │
└────────────────────┬────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────┐
│          DOMAIN LAYER (Entities/Interfaces)     │
│  ┌──────────┐  ┌────────────┐  ┌────────────┐  │
│  │ Persona  │  │ Estudiante │  │  Profesor  │  │
│  │ (abstract)│  │            │  │            │  │
│  └────┬─────┘  └────────────┘  └────────────┘  │
│       │                                          │
│  ┌────▼──────┐  ┌────────────┐  ┌────────────┐ │
│  │Asignatura │  │Inscripcion │  │  Enums     │ │
│  └───────────┘  └────────────┘  └────────────┘ │
└────────────────────┬────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────┐
│         DATA LAYER (Repositories/Context)       │
│  ┌──────────────────────────────────────────┐   │
│  │         Repository<T> (Genérico)        │   │
│  └──────────────┬───────────────────────────┘   │
│                 │                                │
│  ┌──────────────▼───────────────────────────┐   │
│  │  EstudianteRepository                    │   │
│  │  ProfesorRepository                      │   │
│  │  AsignaturaRepository                    │   │
│  │  InscripcionRepository                   │   │
│  └──────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────┐   │
│  │          UnitOfWork                      │   │
│  │  • BeginTransactionAsync()               │   │
│  │  • CommitTransactionAsync() ⚠️ PROBLEMA 5│   │
│  └──────────────────────────────────────────┘   │
└────────────────────┬────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────┐
│                DATABASE (SQL Server)            │
│  • Estudiantes  • Profesores  • Asignaturas    │
│  • Inscripciones                                │
└─────────────────────────────────────────────────┘
```

---

## 🔍 Problemas de Diseño Identificados

### ⚠️ Problema 1: Creación Directa de Objetos (CRÍTICO)

**Ubicación**: `InscripcionService.cs` línea 114

**Código Actual**:
```csharp
// ❌ ANTES - Creación directa con 'new'
public async Task<InscripcionResponseDto> InscribirEstudianteAsync(InscripcionRequestDto request)
{
    // ... validaciones ...

    var inscripcion = new Inscripcion
    {
        EstudianteId = request.EstudianteId,
        AsignaturaId = request.AsignaturaId,
        Observaciones = request.Observaciones
    };

    await _unitOfWork.Inscripciones.AddAsync(inscripcion);
}
```

**Problemas**:
- ❌ Acoplamiento fuerte con la implementación concreta
- ❌ Dificulta el testing (no se puede mockear la creación)
- ❌ Violación del principio Open/Closed
- ❌ No permite diferentes tipos de inscripciones

**Impacto**:
- 🔴 **Alto**: Dificulta extensibilidad y testing

**Solución Propuesta**:
- ✅ **Factory Method Pattern** (Patrón Creacional)

---

### ⚠️ Problema 2: Mapeo de DTOs Duplicado (ALTO)

**Ubicación**: `InscripcionService.cs` línea 284

**Código Actual**:
```csharp
// ❌ ANTES - Mapeo manual repetitivo (25+ líneas)
private InscripcionResponseDto MapToDto(Inscripcion inscripcion, bool exitosa, string mensaje)
{
    return new InscripcionResponseDto
    {
        Id = inscripcion.Id,
        Exitosa = exitosa,
        Mensaje = mensaje,
        EstadoInscripcion = inscripcion.Estado.ToString(),
        FechaInscripcion = inscripcion.FechaInscripcion,
        Estudiante = new EstudianteDto
        {
            Id = inscripcion.Estudiante.Id,
            Matricula = inscripcion.Estudiante.Matricula,
            NombreCompleto = inscripcion.Estudiante.ObtenerNombreCompleto(),
            Carrera = inscripcion.Estudiante.Carrera,
            Semestre = inscripcion.Estudiante.Semestre
        },
        Asignatura = new AsignaturaDto
        {
            Id = inscripcion.Asignatura.Id,
            Codigo = inscripcion.Asignatura.Codigo,
            Nombre = inscripcion.Asignatura.Nombre,
            Creditos = inscripcion.Asignatura.Creditos,
            CuposDisponibles = inscripcion.Asignatura.ObtenerCuposDisponibles(),
            NombreProfesor = inscripcion.Asignatura.Profesor?.ObtenerNombreCompleto()
        }
    };
}
```

**Problemas**:
- ❌ Código duplicado en múltiples servicios (violación DRY)
- ❌ Difícil de mantener al agregar nuevos campos
- ❌ Propenso a errores de mapeo
- ❌ Violación del Single Responsibility Principle

**Impacto**:
- 🟡 **Medio-Alto**: Dificulta mantenimiento

**Solución Propuesta**:
- ✅ **Adapter Pattern** (Patrón Estructural)

---

### ⚠️ Problema 3: Validaciones Dispersas (CRÍTICO)

**Ubicación**: `InscripcionService.InscribirEstudianteAsync()` líneas 36-111

**Código Actual**:
```csharp
// ❌ ANTES - Validaciones inline (165 líneas totales!)
public async Task<InscripcionResponseDto> InscribirEstudianteAsync(InscripcionRequestDto request)
{
    try
    {
        await _unitOfWork.BeginTransactionAsync();

        // Validación 1: Estudiante existe (líneas 41-58)
        var estudiante = await _unitOfWork.Estudiantes.GetWithInscripcionesAsync(request.EstudianteId);
        if (estudiante == null)
        {
            return new InscripcionResponseDto
            {
                Exitosa = false,
                Mensaje = "El estudiante no existe"
            };
        }
        if (!estudiante.Activo) { /* ... */ }

        // Validación 2: Asignatura existe (líneas 61-78)
        var asignatura = await _unitOfWork.Asignaturas.GetWithInscripcionesAsync(request.AsignaturaId);
        if (asignatura == null) { /* ... */ }
        if (!asignatura.Activa) { /* ... */ }

        // Validación 3: No duplicado (líneas 81-91)
        var yaInscrito = await _unitOfWork.Inscripciones
            .EstudianteInscritoEnAsignaturaAsync(request.EstudianteId, request.AsignaturaId);
        if (yaInscrito) { /* ... */ }

        // Validación 4: Cupos disponibles (líneas 94-101)
        if (!asignatura.TieneCuposDisponibles()) { /* ... */ }

        // Validación 5: Límite de créditos (líneas 104-111)
        if (!estudiante.PuedeInscribirse()) { /* ... */ }

        // Creación
        var inscripcion = new Inscripcion { /* ... */ };
        await _unitOfWork.Inscripciones.AddAsync(inscripcion);
        await _unitOfWork.CommitTransactionAsync();

        return /* ... */;
    }
    catch (Exception ex)
    {
        await _unitOfWork.RollbackTransactionAsync();
        return /* ... */;
    }
}
```

**Problemas**:
- ❌ Método muy largo (165 líneas) - violación SRP
- ❌ Validaciones hardcoded no extensibles
- ❌ Difícil agregar nuevas reglas sin modificar el método (violación OCP)
- ❌ Imposible reutilizar validaciones
- ❌ Difícil testear validaciones individualmente

**Impacto**:
- 🔴 **Muy Alto**: Afecta extensibilidad y mantenibilidad

**Solución Propuesta**:
- ✅ **Strategy Pattern** (Patrón de Comportamiento)
- Alternativa: Chain of Responsibility

---

### ⚠️ Problema 4: Acoplamiento en Controladores (MEDIO)

**Ubicación**: `InscripcionesController.cs` líneas 12-14

**Código Actual**:
```csharp
// ❌ ANTES - Múltiples dependencias
public class InscripcionesController : Controller
{
    private readonly IInscripcionService _inscripcionService;
    private readonly IUnitOfWork _unitOfWork;  // ⚠️ No debería estar aquí
    private readonly ILogger<InscripcionesController> _logger;

    public InscripcionesController(
        IInscripcionService inscripcionService,
        IUnitOfWork unitOfWork,
        ILogger<InscripcionesController> logger)
    {
        _inscripcionService = inscripcionService;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    // El controlador accede directamente al UnitOfWork
    public async Task<IActionResult> Index(string? estado)
    {
        IEnumerable<Inscripcion> inscripciones;

        if (!string.IsNullOrEmpty(estado))
        {
            inscripciones = await _unitOfWork.Inscripciones.GetByEstadoAsync(estadoEnum);
        }
        else
        {
            inscripciones = await _unitOfWork.Inscripciones.GetAllAsync();
        }

        return View(inscripciones);
    }
}
```

**Problemas**:
- ❌ Controlador conoce detalles de infraestructura (UnitOfWork)
- ❌ Violación del principio de mínimo conocimiento (Law of Demeter)
- ❌ Dificulta el testing del controlador
- ❌ Duplicación de lógica de acceso a datos

**Impacto**:
- 🟡 **Medio**: Afecta separación de responsabilidades

**Solución Propuesta**:
- ✅ Mover toda la lógica al **InscripcionService**
- Alternativa: Facade Pattern

---

### ⚠️ Problema 5: Transacciones Repetidas (MEDIO)

**Ubicación**: Métodos de `InscripcionService.cs`

**Código Actual**:
```csharp
// ❌ ANTES - Patrón repetido en 4+ métodos

// Método 1: InscribirEstudianteAsync() - líneas 33-164
public async Task<InscripcionResponseDto> InscribirEstudianteAsync(...)
{
    try
    {
        await _unitOfWork.BeginTransactionAsync();
        // ... lógica ...
        await _unitOfWork.CommitTransactionAsync();
        return /* éxito */;
    }
    catch (Exception ex)
    {
        await _unitOfWork.RollbackTransactionAsync();
        return /* error */;
    }
}

// Método 2: AprobarInscripcionAsync() - líneas 167-199
public async Task<InscripcionResponseDto> AprobarInscripcionAsync(int inscripcionId)
{
    try
    {
        await _unitOfWork.BeginTransactionAsync();  // 🔁 DUPLICADO
        // ... lógica ...
        await _unitOfWork.CommitTransactionAsync(); // 🔁 DUPLICADO
        return /* éxito */;
    }
    catch (Exception ex)
    {
        await _unitOfWork.RollbackTransactionAsync(); // 🔁 DUPLICADO
        return /* error */;
    }
}

// Método 3: RechazarInscripcionAsync() - líneas 201-233
// Mismo patrón repetido...

// Método 4: CancelarInscripcionAsync() - líneas 235-267
// Mismo patrón repetido...
```

**Problemas**:
- ❌ Código duplicado en 4 métodos (violación DRY)
- ❌ Fácil olvidar hacer rollback
- ❌ Difícil cambiar la estrategia de transacciones
- ❌ Más código que mantener

**Impacto**:
- 🟡 **Medio**: Afecta mantenibilidad

**Solución Propuesta**:
- ✅ **Template Method Pattern**
- Alternativa: Decorator Pattern o Aspect-Oriented Programming

---

### ⚠️ Problema 6: Sin Notificaciones de Eventos (BAJO)

**Ubicación**: Entidad `Inscripcion` y servicios

**Código Actual**:
```csharp
// ❌ ANTES - Sin eventos
public class Inscripcion
{
    public void Aprobar()
    {
        if (Estado != EstadoInscripcion.Pendiente)
            throw new InvalidOperationException("...");

        Estado = EstadoInscripcion.Aprobada;
        FechaActualizacion = DateTime.UtcNow;

        // ⚠️ No hay notificación de evento
        // ⚠️ No se actualiza automáticamente estadísticas
        // ⚠️ No se envían correos/notificaciones
    }
}
```

**Problemas**:
- ❌ Sistema no reactivo a cambios de estado
- ❌ Difícil agregar funcionalidades como notificaciones, auditoría, estadísticas
- ❌ Violación del Open/Closed Principle para nuevas funcionalidades

**Impacto**:
- 🟢 **Bajo**: No crítico actualmente, pero limita funcionalidades futuras

**Solución Propuesta**:
- ✅ **Observer Pattern** con Domain Events
- Implementar sistema de eventos de dominio

---

### ⚠️ Problema 7: Cálculos No Extensibles (BAJO)

**Ubicación**: Métodos de cálculo en entidades

**Código Actual**:
```csharp
// ❌ ANTES - Lógica de cálculo hardcoded
public class Asignatura
{
    public bool TieneCuposDisponibles()
    {
        var inscritos = Inscripciones.Count(i => i.Activa);
        return inscritos < CupoMaximo;
    }

    public decimal ObtenerPorcentajeOcupacion()
    {
        if (CupoMaximo == 0) return 0;
        var inscritos = Inscripciones.Count(i => i.Activa);
        return (decimal)inscritos / CupoMaximo * 100;
    }
}

public class Estudiante
{
    public bool PuedeInscribirse(int creditosMaximos = 24)
    {
        var creditosActuales = Inscripciones
            .Where(i => i.Activa)
            .Sum(i => i.Asignatura.Creditos);

        return creditosActuales < creditosMaximos;
    }
}
```

**Problemas**:
- ❌ No permite diferentes estrategias de cálculo
- ❌ Difícil cambiar reglas de negocio (ej: créditos variables por carrera)
- ❌ No se puede personalizar por tipo de estudiante

**Impacto**:
- 🟢 **Bajo**: Funciona correctamente, pero no es extensible

**Solución Propuesta**:
- ✅ **Strategy Pattern** para cálculos y reglas
- Crear estrategias intercambiables

---

## 🚨 Análisis de Violaciones SOLID

### **S** - Single Responsibility Principle (Violado ⚠️)

**Clase**: `InscripcionService`

**Problema**: El método `InscribirEstudianteAsync()` tiene múltiples responsabilidades:
1. Gestionar transacciones
2. Validar estudiante
3. Validar asignatura
4. Verificar duplicados
5. Controlar cupos
6. Verificar créditos
7. Crear inscripción
8. Mapear a DTO

**Solución**: Separar validaciones en clases independientes (Strategy Pattern)

---

### **O** - Open/Closed Principle (Violado ⚠️)

**Problema**: Para agregar una nueva validación de inscripción, se debe **modificar** el método `InscribirEstudianteAsync()`.

**Ejemplo**: Si queremos validar prerrequisitos:
```csharp
// ❌ Requiere modificar el método existente
public async Task<InscripcionResponseDto> InscribirEstudianteAsync(...)
{
    // ... validaciones existentes ...

    // ⚠️ Nueva validación - MODIFICA CÓDIGO EXISTENTE
    if (!await ValidarPrerrequisitos(estudiante, asignatura))
    {
        return new InscripcionResponseDto { Exitosa = false, Mensaje = "..." };
    }

    // ...
}
```

**Solución**: Strategy Pattern permite agregar validaciones sin modificar código existente.

---

### **L** - Liskov Substitution Principle (✅ Cumple)

**Análisis**: La herencia `Persona → Estudiante, Profesor` es correcta:
- Métodos sobrescritos mantienen el comportamiento esperado
- Se puede usar `Persona` donde se espera `Estudiante` o `Profesor`

---

### **I** - Interface Segregation Principle (✅ Mayormente Cumple)

**Análisis**: Las interfaces están bien segregadas:
- `IRepository<T>` - Operaciones CRUD genéricas
- `IEstudianteRepository` - Operaciones específicas de estudiantes
- Cada repositorio tiene su propia interfaz

---

### **D** - Dependency Inversion Principle (Violado ⚠️)

**Problema**: `InscripcionService` depende de la creación directa de objetos concretos:

```csharp
// ❌ Depende de implementación concreta
var inscripcion = new Inscripcion { ... };
```

**Solución**: Depender de abstracción (Factory):
```csharp
// ✅ Depende de abstracción
var inscripcion = await _inscripcionFactory.CreateAsync(request);
```

---

## 📊 Métricas del Sistema

### Complejidad Ciclomática

| Clase/Método | Líneas | Complejidad | Estado |
|--------------|--------|-------------|--------|
| `InscripcionService.InscribirEstudianteAsync()` | 165 | Alta (>15) | 🔴 Crítico |
| `InscripcionService.AprobarInscripcionAsync()` | 31 | Media | 🟡 Aceptable |
| `InscripcionService.MapToDto()` | 28 | Baja | 🟢 OK |
| `InscripcionesController.Create()` | 25 | Media | 🟡 Aceptable |

**Recomendación**: Métodos con >100 líneas o complejidad >10 deben ser refactorizados.

---

### Cobertura de Código

| Capa | Cobertura | Estado |
|------|-----------|--------|
| Domain (Entidades) | 0% | ❌ Sin tests |
| Application (Servicios) | 0% | ❌ Sin tests |
| Data (Repositorios) | 0% | ❌ Sin tests |
| Presentation (Controladores) | 0% | ❌ Sin tests |

**Objetivo**: Alcanzar >80% de cobertura con pruebas unitarias (Etapa 4).

---

### Acoplamiento y Cohesión

| Componente | Acoplamiento Aferente (Ca) | Acoplamiento Eferente (Ce) | Inestabilidad (I = Ce/(Ca+Ce)) |
|------------|---------------------------|---------------------------|-------------------------------|
| Domain.Entities | 15 | 0 | 0.00 (Estable) ✅ |
| Domain.Interfaces | 8 | 0 | 0.00 (Estable) ✅ |
| Application.Services | 4 | 6 | 0.60 (Semi-estable) 🟡 |
| Data.Repositories | 0 | 4 | 1.00 (Inestable) 🔴 |

**Interpretación**:
- **Domain**: Muy estable (no depende de nada) ✅
- **Application**: Aceptable, pero puede mejorar 🟡
- **Data**: Normal para capa de infraestructura 🟢

---

## 📐 Diagramas UML

### Diagrama Completo

Se han creado 2 versiones del diagrama UML inicial:

1. **Formato Mermaid**: `UML_Inicial_SistemaActual.md`
   - Compatible con GitHub, GitLab, VSCode
   - Incluye colores y notas explicativas

2. **Formato PlantUML**: `UML_Inicial_SistemaActual.puml`
   - Compatible con herramientas profesionales
   - Generación de imágenes PNG/SVG

### Visualización Rápida

```
Diagrams/
├── UML_Inicial_SistemaActual.md     ← Ver en GitHub/VSCode
├── UML_Inicial_SistemaActual.puml   ← Generar con PlantUML
└── Etapa1_Analisis_Sistema.md       ← Este documento
```

**Para visualizar**:
- **Mermaid**: Abrir `.md` en GitHub o VSCode con extensión Mermaid
- **PlantUML**: Usar https://www.plantuml.com/plantuml o extensión VSCode

---

## 🎯 Recomendaciones

### Prioridad Alta 🔴

1. **Implementar Factory Method Pattern**
   - Resolver Problema 1 (Creación directa de objetos)
   - Mejorar testabilidad y extensibilidad

2. **Implementar Strategy Pattern**
   - Resolver Problema 3 (Validaciones dispersas)
   - Reducir complejidad de `InscribirEstudianteAsync()`
   - Hacer sistema extensible para nuevas validaciones

3. **Implementar Adapter Pattern**
   - Resolver Problema 2 (Mapeo de DTOs)
   - Eliminar código duplicado
   - Centralizar lógica de mapeo

### Prioridad Media 🟡

4. **Refactorizar Controladores**
   - Resolver Problema 4 (Acoplamiento)
   - Mover lógica a servicios

5. **Template Method para Transacciones**
   - Resolver Problema 5 (Transacciones repetidas)
   - Reducir duplicación

### Prioridad Baja 🟢

6. **Observer Pattern para Eventos**
   - Resolver Problema 6 (Sin notificaciones)
   - Preparar para funcionalidades futuras

7. **Strategy para Cálculos**
   - Resolver Problema 7 (Cálculos no extensibles)
   - Permitir reglas de negocio personalizables

---

## 📌 Conclusión de la Etapa 1

### ✅ Logros

1. ✅ Análisis completo de la estructura del sistema
2. ✅ Identificación de 7 problemas de diseño
3. ✅ Documentación de violaciones SOLID
4. ✅ Creación de diagramas UML en 2 formatos
5. ✅ Establecimiento de métricas base

### 🎯 Próximos Pasos (Etapa 2)

Se implementarán **3 patrones de diseño** para resolver los problemas críticos:

1. **Factory Method Pattern** (Creacional)
   - Para creación de inscripciones
   - Resolver Problema 1

2. **Adapter Pattern** (Estructural)
   - Para mapeo de DTOs
   - Resolver Problema 2

3. **Strategy Pattern** (Comportamiento)
   - Para validaciones de inscripción
   - Resolver Problema 3

Estos patrones resolverán los **3 problemas críticos** identificados y mejorarán significativamente:
- ✅ Extensibilidad
- ✅ Mantenibilidad
- ✅ Testabilidad
- ✅ Cumplimiento de principios SOLID

---

**Estado**: ✅ Etapa 1 COMPLETADA
**Siguiente**: 🚀 Etapa 2 - Aplicación de Patrones de Diseño

---

**Documento generado para**: Proyecto Académico
**Autor**: Análisis del Sistema de Gestión Académica
**Versión**: 1.0 - Estado Inicial
**Fecha**: 2024
