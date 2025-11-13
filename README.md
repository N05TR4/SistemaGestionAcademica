# Sistema de Gestión Académica

## Descripción

Sistema integral de gestión académica desarrollado en **ASP.NET Core MVC** que permite administrar estudiantes, profesores, asignaturas e inscripciones. El proyecto demuestra la aplicación práctica de los **principios de Programación Orientada a Objetos (POO)** incluyendo herencia, encapsulamiento, abstracción y polimorfismo.

## Características Principales

✅ **Gestión de Estudiantes**
- Registro y administración de información estudiantil
- Control de matrícula, carrera y semestre
- Seguimiento de promedio acumulado y créditos
- Validación de carga académica permitida

✅ **Gestión de Profesores**
- Administración de datos del personal docente
- Grados académicos y especialidades
- Control de carga académica (máximo 4 asignaturas)
- Gestión de asignaturas impartidas

✅ **Gestión de Asignaturas**
- Catálogo de materias con códigos únicos
- Control de cupos y créditos
- Asignación de profesores
- Gestión de prerrequisitos
- Cálculo de porcentaje de ocupación

✅ **Sistema de Inscripciones**
- Proceso completo de inscripción con validaciones
- Estados: Pendiente, Aprobada, Rechazada, Cancelada, Completada
- Verificación automática de cupos y créditos
- Gestión de calificaciones finales
- Historial académico completo

## Principios de POO Implementados

### 1. Herencia (Inheritance)

El sistema utiliza una clase base abstracta `Persona` de la cual heredan `Estudiante` y `Profesor`:

```csharp
// Clase base abstracta
public abstract class Persona
{
    public int Id { get; protected set; }
    public string Nombre { get; set; }
    public string Apellido { get; set; }
    public string Email { get; set; }

    public abstract string ObtenerRol();
    public virtual string ObtenerNombreCompleto()
        => $"{Nombre} {Apellido}";
}

// Clases derivadas
public class Estudiante : Persona
{
    public string Matricula { get; set; }
    public override string ObtenerRol() => "Estudiante";
}

public class Profesor : Persona
{
    public string NumeroEmpleado { get; set; }
    public override string ObtenerRol() => "Profesor";
}
```

**Beneficios:**
- Reutilización de código común
- Jerarquía clara de entidades
- Facilita el mantenimiento

### 2. Encapsulamiento (Encapsulation)

Todas las entidades encapsulan sus datos con validaciones:

```csharp
public class Estudiante : Persona
{
    private string _matricula;

    public string Matricula
    {
        get => _matricula;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("La matrícula no puede estar vacía");
            _matricula = value.Trim().ToUpper();
        }
    }

    public void ActualizarPromedio(decimal nuevoPromedio)
    {
        if (nuevoPromedio < 0 || nuevoPromedio > 10)
            throw new ArgumentException("El promedio debe estar entre 0 y 10");
        PromedioAcumulado = nuevoPromedio;
    }
}
```

**Beneficios:**
- Datos protegidos contra valores inválidos
- Validaciones centralizadas
- Control total sobre cambios de estado

### 3. Abstracción (Abstraction)

La clase `Persona` define comportamiento abstracto que debe ser implementado:

```csharp
public abstract class Persona
{
    // Método abstracto que fuerza implementación
    public abstract string ObtenerRol();
}
```

### 4. Polimorfismo (Polymorphism)

Métodos virtuales sobrescritos en clases derivadas:

```csharp
// En Persona (clase base)
public virtual string ObtenerNombreCompleto()
    => $"{Nombre} {Apellido}";

// En Estudiante
public override string ObtenerNombreCompleto()
    => $"{base.ObtenerNombreCompleto()} ({Matricula})";

// En Profesor
public override string ObtenerNombreCompleto()
    => $"{ObtenerTitulo()} {base.ObtenerNombreCompleto()} ({NumeroEmpleado})";
```

## Arquitectura del Sistema

El proyecto implementa **Clean Architecture** con separación en capas:

```
SistemaGestiónAcadémica/
│
├── Domain/                      # Capa de Dominio
│   ├── Entities/               # Entidades del negocio
│   │   ├── Persona.cs         # Clase base abstracta
│   │   ├── Estudiante.cs      # Hereda de Persona
│   │   ├── Profesor.cs        # Hereda de Persona
│   │   ├── Asignatura.cs
│   │   └── Inscripcion.cs
│   └── Interfaces/            # Contratos de repositorios
│       ├── IRepository.cs
│       ├── IEstudianteRepository.cs
│       ├── IProfesorRepository.cs
│       ├── IAsignaturaRepository.cs
│       ├── IInscripcionRepository.cs
│       └── IUnitOfWork.cs
│
├── Application/                # Capa de Aplicación
│   ├── Services/              # Lógica de negocio
│   │   └── InscripcionService.cs
│   ├── Interfaces/
│   │   └── IInscripcionService.cs
│   └── DTOs/                  # Objetos de transferencia
│       └── InscripcionRequestDto.cs
│
├── Data/                       # Capa de Acceso a Datos
│   ├── Context/
│   │   └── AcademicDbContext.cs
│   └── Repositories/          # Implementación de repositorios
│       ├── Repository.cs      # Repositorio genérico
│       ├── EstudianteRepository.cs
│       ├── ProfesorRepository.cs
│       ├── AsignaturaRepository.cs
│       ├── InscripcionRepository.cs
│       └── UnitOfWork.cs
│
├── Infrastructure/             # Configuración de infraestructura
│   └── DependencyInjection/
│       └── DependencyInjection.cs
│
├── Controllers/                # Capa de Presentación
│   ├── EstudiantesController.cs
│   ├── ProfesoresController.cs
│   ├── AsignaturasController.cs
│   └── InscripcionesController.cs
│
├── Views/                      # Vistas Razor
├── wwwroot/                    # Recursos estáticos
└── Diagrams/                   # Documentación visual
    ├── DiagramaClases.md
    ├── InscripcionMaterias_DiagramaSecuencia.md
    ├── AprobacionInscripcion_DiagramaSecuencia.md
    └── AsignacionCalificaciones_DiagramaSecuencia.md
```

### Patrones de Diseño Utilizados

1. **Repository Pattern**
   - Abstrae el acceso a datos
   - Facilita pruebas unitarias
   - Permite cambiar proveedores de datos

2. **Unit of Work Pattern**
   - Coordina operaciones de múltiples repositorios
   - Gestiona transacciones
   - Garantiza consistencia de datos

3. **Dependency Injection**
   - Inversión de control
   - Código desacoplado
   - Fácil testing

4. **State Pattern**
   - Gestión de estados en `Inscripcion`
   - Transiciones controladas
   - Validaciones por estado

## Diagramas

### Diagrama de Clases

Muestra la estructura completa del sistema con herencia, encapsulamiento y relaciones:

![Diagrama de Clases](Diagrams/DiagramaClases.md)

**Puntos clave:**
- Herencia: `Persona` → `Estudiante`, `Profesor`
- Relaciones: 1:N entre `Profesor` y `Asignatura`
- Relación N:M entre `Estudiante` y `Asignatura` mediante `Inscripcion`

### Diagramas de Secuencia

#### 1. Inscripción de Materias
Documenta el proceso completo con 5 validaciones:
1. Validación de estudiante
2. Validación de asignatura
3. Verificación de duplicados
4. Control de cupos
5. Límite de créditos (24 máximo)

[Ver diagrama completo](Diagrams/InscripcionMaterias_DiagramaSecuencia.md)

#### 2. Aprobación de Inscripción
Cambio de estado de Pendiente → Aprobada

[Ver diagrama completo](Diagrams/AprobacionInscripcion_DiagramaSecuencia.md)

#### 3. Asignación de Calificaciones
Establecimiento de calificación final y cambio a estado Completada

[Ver diagrama completo](Diagrams/AsignacionCalificaciones_DiagramaSecuencia.md)

## Modelo de Datos

### Entidades Principales

#### Persona (Abstracta)
```
- Id: int
- Nombre: string (validado)
- Apellido: string (validado)
- Email: string (validado con @)
- Documento: string
- Telefono: string
- FechaRegistro: DateTime
- Activo: bool
```

#### Estudiante : Persona
```
- Matricula: string (único)
- Carrera: string
- Semestre: int
- PromedioAcumulado: decimal
- CreditosAcumulados: int
- Inscripciones: ICollection<Inscripcion>
```

#### Profesor : Persona
```
- NumeroEmpleado: string (único)
- Departamento: string
- GradoAcademico: enum (Licenciatura, Maestria, Doctorado, Posdoctorado)
- Especialidad: string
- Salario: decimal (encapsulado)
- AñosExperiencia: int
- Asignaturas: ICollection<Asignatura>
```

#### Asignatura
```
- Id: int
- Codigo: string (único)
- Nombre: string
- Descripcion: string
- Creditos: int
- HorasSemanales: int
- CupoMaximo: int
- ProfesorId: int?
- Semestre: string
- Año: int
- Activa: bool
- Prerrequisitos: string
- Inscripciones: ICollection<Inscripcion>
```

#### Inscripcion
```
- Id: int
- EstudianteId: int
- AsignaturaId: int
- FechaInscripcion: DateTime
- Estado: enum (Pendiente, Aprobada, Rechazada, Cancelada, Completada)
- CalificacionFinal: decimal?
- Activa: bool
- FechaActualizacion: DateTime?
- Observaciones: string
- MotivoRechazo: string
```

### Máquina de Estados - Inscripción

```
┌──────────┐
│ Pendiente│ ◄─── Estado inicial
└────┬─────┘
     │
     ├──► Aprobar() ──────────► Aprobada
     │
     └──► Rechazar(motivo) ───► Rechazada

┌──────────┐
│ Aprobada │
└────┬─────┘
     │
     ├──► EstablecerCalificacionFinal() ──► Completada
     │
     └──► Cancelar(motivo) ────────────────► Cancelada
```

## Reglas de Negocio

### Inscripciones

1. **Límite de Créditos**
   - Máximo 24 créditos por período académico
   - Se valida al inscribir nueva asignatura

2. **Control de Cupos**
   - Cada asignatura tiene cupo máximo
   - No se permite exceder el cupo

3. **Unicidad**
   - Un estudiante no puede inscribirse dos veces en la misma asignatura activa

4. **Estados Activos**
   - Solo estudiantes y asignaturas activos pueden participar

5. **Transiciones de Estado**
   - Pendiente → Aprobada: Requiere acción de administrador
   - Aprobada → Completada: Requiere calificación (0-10)
   - Pendiente → Rechazada: Requiere motivo
   - Cualquier estado → Cancelada: Requiere motivo (excepto Completada)

### Calificaciones

1. **Rango Válido**: 0.0 - 10.0
2. **Calificación Aprobatoria**: ≥ 6.0
3. **Estado Requerido**: Solo inscripciones "Aprobadas" pueden ser calificadas
4. **Inmutabilidad**: Una vez completada, la inscripción no puede modificarse

### Profesores

1. **Carga Académica**: Máximo 4 asignaturas activas simultáneas
2. **Asignación**: Una asignatura solo puede tener un profesor

## Instalación y Configuración

### Requisitos Previos

- .NET 8.0 SDK o superior
- SQL Server (LocalDB, Express o completo)
- Visual Studio 2022 o VS Code
- SQL Server Management Studio (opcional)

### Pasos de Instalación

1. **Clonar el repositorio**
```bash
git clone <url-del-repositorio>
cd SistemaGestiónAcadémica
```

2. **Configurar cadena de conexión**

Editar `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=SistemaAcademicoDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

3. **Aplicar migraciones**
```bash
dotnet ef database update
```

4. **Ejecutar la aplicación**
```bash
dotnet run
```

5. **Acceder a la aplicación**
```
https://localhost:5001
```

## Uso del Sistema

### Gestión de Estudiantes

1. Ir a `/Estudiantes`
2. Crear nuevo estudiante con:
   - Datos personales (nombre, apellido, email, documento)
   - Matrícula (generada o asignada)
   - Carrera y semestre

### Gestión de Profesores

1. Ir a `/Profesores`
2. Registrar profesor con:
   - Información personal
   - Número de empleado
   - Grado académico y especialidad
   - Departamento

### Gestión de Asignaturas

1. Ir a `/Asignaturas`
2. Crear asignatura con:
   - Código único (ej: PROG-101)
   - Nombre y descripción
   - Créditos y horas semanales
   - Cupo máximo
   - Asignar profesor

### Proceso de Inscripción

1. Ir a `/Inscripciones/Create`
2. Seleccionar estudiante (dropdown)
3. Seleccionar asignatura (dropdown)
4. Agregar observaciones (opcional)
5. Enviar formulario

**Validaciones automáticas:**
- ✅ Estudiante y asignatura existen y están activos
- ✅ No hay inscripción duplicada
- ✅ Hay cupos disponibles
- ✅ No excede límite de 24 créditos

6. Inscripción queda en estado "Pendiente"

### Aprobación de Inscripción

1. Ir a `/Inscripciones/Details/{id}`
2. Click en botón "Aprobar"
3. Estado cambia a "Aprobada"

### Asignación de Calificación

1. Acceder a inscripción aprobada
2. Click en "Establecer Calificación"
3. Ingresar calificación (0-10)
4. Confirmar
5. Estado cambia a "Completada"

## API de Servicios

### InscripcionService

```csharp
public interface IInscripcionService
{
    // Inscribir estudiante en asignatura
    Task<InscripcionResponseDto> InscribirEstudianteAsync(
        InscripcionRequestDto request);

    // Aprobar inscripción pendiente
    Task<InscripcionResponseDto> AprobarInscripcionAsync(
        int inscripcionId);

    // Rechazar inscripción con motivo
    Task<InscripcionResponseDto> RechazarInscripcionAsync(
        int inscripcionId, string motivo);

    // Cancelar inscripción
    Task<InscripcionResponseDto> CancelarInscripcionAsync(
        int inscripcionId, string motivo);

    // Obtener inscripciones activas de un estudiante
    Task<IEnumerable<InscripcionResponseDto>> ObtenerInscripcionesActivasAsync(
        int estudianteId);

    // Obtener historial académico completo
    Task<IEnumerable<InscripcionResponseDto>> ObtenerHistorialAcademicoAsync(
        int estudianteId);
}
```

## Testing

### Validaciones a Probar

#### Entidad Persona
```csharp
[Test]
public void Nombre_NoDebeAceptarValorVacio()
{
    var estudiante = new Estudiante();
    Assert.Throws<ArgumentException>(() => estudiante.Nombre = "");
}

[Test]
public void Email_DebeContenerArroba()
{
    var estudiante = new Estudiante();
    Assert.Throws<ArgumentException>(() => estudiante.Email = "invalido");
}
```

#### Entidad Estudiante
```csharp
[Test]
public void ActualizarPromedio_DebeValidarRango()
{
    var estudiante = new Estudiante();
    Assert.Throws<ArgumentException>(() => estudiante.ActualizarPromedio(11));
}

[Test]
public void PuedeInscribirse_DebeRetornarFalseSiExcedeLimite()
{
    var estudiante = CrearEstudianteConCreditosMaximos();
    Assert.IsFalse(estudiante.PuedeInscribirse());
}
```

#### Entidad Inscripcion
```csharp
[Test]
public void Aprobar_SoloDebeFuncionarSiEstaPendiente()
{
    var inscripcion = new Inscripcion();
    inscripcion.Aprobar(); // OK
    Assert.Throws<InvalidOperationException>(() => inscripcion.Aprobar());
}

[Test]
public void EstablecerCalificacion_DebeValidarRango()
{
    var inscripcion = new Inscripcion();
    inscripcion.Aprobar();
    Assert.Throws<ArgumentException>(() =>
        inscripcion.EstablecerCalificacionFinal(11));
}
```

## Mejoras Futuras

### Funcionalidades
- [ ] Sistema de notificaciones por email
- [ ] Generación de reportes en PDF
- [ ] Dashboard con estadísticas
- [ ] Gestión de horarios y prevención de conflictos
- [ ] Validación de prerrequisitos
- [ ] Sistema de pagos y aranceles
- [ ] Portal del estudiante
- [ ] Portal del profesor
- [ ] Aplicación móvil

### Técnicas
- [ ] Implementar caché (Redis)
- [ ] Agregar logging (Serilog)
- [ ] Tests unitarios completos
- [ ] Tests de integración
- [ ] CI/CD con GitHub Actions
- [ ] Documentación API con Swagger
- [ ] Autenticación y autorización (Identity)
- [ ] Implementar CQRS
- [ ] Agregar Event Sourcing

## Tecnologías Utilizadas

- **Framework:** ASP.NET Core 8.0 MVC
- **Lenguaje:** C# 12
- **ORM:** Entity Framework Core 8
- **Base de Datos:** SQL Server
- **Frontend:** Razor Views, Bootstrap 5
- **Validación:** Data Annotations, FluentValidation
- **Arquitectura:** Clean Architecture
- **Patrones:** Repository, Unit of Work, Dependency Injection

## Contribuir

Las contribuciones son bienvenidas. Por favor:

1. Fork el proyecto
2. Crear una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abrir un Pull Request

## Licencia

Este proyecto es de código abierto y está disponible bajo la [Licencia MIT](LICENSE).

## Autor

Desarrollado como proyecto académico para demostrar principios de POO y arquitectura de software.

## Soporte

Para preguntas o problemas, por favor abrir un issue en el repositorio.

---

## Resumen de Conceptos POO Demostrados

| Concepto | Implementación | Archivos |
|----------|----------------|----------|
| **Herencia** | `Persona` → `Estudiante`, `Profesor` | `Domain/Entities/` |
| **Encapsulamiento** | Propiedades privadas con validación | Todas las entidades |
| **Abstracción** | Clase y método abstractos | `Persona.cs` |
| **Polimorfismo** | Métodos `override` | `Estudiante.cs`, `Profesor.cs` |
| **Composición** | `Estudiante` tiene `Inscripciones` | Relaciones entre entidades |

---

**¡Gracias por revisar este proyecto!**
