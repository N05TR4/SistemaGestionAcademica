# Diagrama de Clases - Sistema de Gestión Académica

## Descripción
Este diagrama muestra la estructura completa de clases del sistema, destacando la **herencia**, el **encapsulamiento** y las relaciones entre entidades.

## Diagrama de Clases (Formato Mermaid)

```mermaid
classDiagram
    %% Clase base abstracta Persona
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

    %% Clase Estudiante (hereda de Persona)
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

    %% Clase Profesor (hereda de Persona)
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

    %% Enumeración GradoAcademico
    class GradoAcademico {
        <<enumeration>>
        Licenciatura
        Maestria
        Doctorado
        Posdoctorado
    }

    %% Clase Asignatura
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

    %% Clase Inscripcion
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

    %% Enumeración EstadoInscripcion
    class EstadoInscripcion {
        <<enumeration>>
        Pendiente
        Aprobada
        Rechazada
        Cancelada
        Completada
    }

    %% Relaciones de herencia
    Persona <|-- Estudiante : hereda
    Persona <|-- Profesor : hereda

    %% Relaciones de composición/asociación
    Profesor "1" --> "0..*" Asignatura : imparte
    Profesor --> GradoAcademico : tiene

    Estudiante "1" --> "0..*" Inscripcion : realiza
    Asignatura "1" --> "0..*" Inscripcion : contiene

    Inscripcion --> EstadoInscripcion : tiene
    Inscripcion "n" --> "1" Estudiante : pertenece a
    Inscripcion "n" --> "1" Asignatura : pertenece a

    %% Notas sobre diseño
    note for Persona "Clase base abstracta que implementa\nherencia y encapsulamiento.\nDefine propiedades comunes para\nEstudiantes y Profesores."

    note for Estudiante "Hereda de Persona.\nImplementa validaciones\ny lógica de negocio específica\npara estudiantes."

    note for Profesor "Hereda de Persona.\nEncapsula información salarial\ny gestión de carga académica."

    note for Inscripcion "Entidad central que relaciona\nEstudiantes con Asignaturas.\nImplementa máquina de estados."
```

---

## Diagrama de Clases (Formato PlantUML)

```plantuml
@startuml DiagramaClases

' Estilos
skinparam classAttributeIconSize 0
skinparam shadowing false
skinparam class {
    BackgroundColor<<abstract>> LightYellow
    BackgroundColor<<enumeration>> LightBlue
    BorderColor Black
    ArrowColor Black
}

' Clase abstracta Persona
abstract class Persona {
    # {field} Id : int
    - {field} _nombre : string
    - {field} _apellido : string
    - {field} _email : string
    + {field} Nombre : string
    + {field} Apellido : string
    + {field} Email : string
    + {field} Documento : string
    + {field} Telefono : string
    + {field} FechaRegistro : DateTime
    + {field} Activo : bool
    + {field} NombreCompleto : string
    --
    + {method} ObtenerNombreCompleto() : string
    + {abstract} ObtenerRol() : string
}

note right of Persona
  <b>Clase base abstracta</b>
  Demuestra HERENCIA
  y ENCAPSULAMIENTO

  Propiedades privadas
  con validación
end note

' Clase Estudiante
class Estudiante {
    - {field} _matricula : string
    + {field} Matricula : string
    + {field} Carrera : string
    + {field} Semestre : int
    + {field} PromedioAcumulado : decimal
    + {field} CreditosAcumulados : int
    + {field} Inscripciones : ICollection<Inscripcion>
    + {field} NombreCompletoConMatricula : string
    --
    + {method} ObtenerRol() : string
    + {method} ObtenerNombreCompleto() : string
    + {method} ActualizarPromedio(decimal) : void
    + {method} AgregarCreditos(int) : void
    + {method} PuedeInscribirse(int) : bool
}

note right of Estudiante
  Hereda de Persona
  Encapsula lógica de
  gestión académica
end note

' Clase Profesor
class Profesor {
    - {field} _numeroEmpleado : string
    - {field} _salario : decimal
    + {field} NumeroEmpleado : string
    + {field} Departamento : string
    + {field} GradoAcademico : GradoAcademico
    + {field} Especialidad : string
    + {field} Salario : decimal
    + {field} AñosExperiencia : int
    + {field} Asignaturas : ICollection<Asignatura>
    --
    + {method} ObtenerRol() : string
    + {method} ObtenerNombreCompleto() : string
    - {method} ObtenerTitulo() : string
    + {method} EstablecerSalario(decimal) : void
    + {method} PuedeImpartirAsignatura(int) : bool
    + {method} CalcularCargaAcademica() : int
}

note right of Profesor
  Hereda de Persona
  Salario encapsulado
  con setter privado
end note

' Enumeración GradoAcademico
enum GradoAcademico {
    Licenciatura
    Maestria
    Doctorado
    Posdoctorado
}

' Clase Asignatura
class Asignatura {
    - {field} _codigo : string
    - {field} _nombre : string
    - {field} _creditos : int
    - {field} _cupoMaximo : int
    + {field} Id : int
    + {field} Codigo : string
    + {field} Nombre : string
    + {field} Descripcion : string
    + {field} Creditos : int
    + {field} HorasSemanales : int
    + {field} CupoMaximo : int
    + {field} ProfesorId : int?
    + {field} Profesor : Profesor
    + {field} Semestre : string
    + {field} Año : int
    + {field} Activa : bool
    + {field} Inscripciones : ICollection<Inscripcion>
    + {field} Prerrequisitos : string
    + {field} NombreConCodigo : string
    --
    + {method} TieneCuposDisponibles() : bool
    + {method} ObtenerCuposDisponibles() : int
    + {method} ObtenerPorcentajeOcupacion() : decimal
}

note bottom of Asignatura
  Encapsula validaciones
  de cupos y créditos
end note

' Clase Inscripcion
class Inscripcion {
    + {field} Id : int
    + {field} EstudianteId : int
    + {field} Estudiante : Estudiante
    + {field} AsignaturaId : int
    + {field} Asignatura : Asignatura
    + {field} FechaInscripcion : DateTime
    + {field} Estado : EstadoInscripcion
    + {field} CalificacionFinal : decimal?
    + {field} Activa : bool
    + {field} FechaActualizacion : DateTime?
    + {field} Observaciones : string
    + {field} MotivoRechazo : string
    --
    + {method} Aprobar() : void
    + {method} Rechazar(string) : void
    + {method} Cancelar(string) : void
    + {method} EstablecerCalificacionFinal(decimal) : void
    + {method} EstaAprobada(decimal) : bool
}

note bottom of Inscripcion
  Implementa máquina de estados
  con transiciones controladas
end note

' Enumeración EstadoInscripcion
enum EstadoInscripcion {
    Pendiente
    Aprobada
    Rechazada
    Cancelada
    Completada
}

' Relaciones de herencia
Persona <|-- Estudiante
Persona <|-- Profesor

' Relaciones de asociación
Profesor "1" --> "0..*" Asignatura : imparte
Profesor --> GradoAcademico : tiene

Estudiante "1" --> "0..*" Inscripcion : realiza
Asignatura "1" --> "0..*" Inscripcion : tiene

Inscripcion --> EstadoInscripcion : tiene
Inscripcion "n" --> "1" Estudiante : pertenece
Inscripcion "n" --> "1" Asignatura : pertenece

@enduml
```

---

## Principios de POO Demostrados

### 1. Herencia (Inheritance)
- **Clase Base:** `Persona` (abstracta)
- **Clases Derivadas:** `Estudiante` y `Profesor`
- Ambas clases heredan propiedades y métodos comunes:
  - Nombre, Apellido, Email, Documento, Teléfono
  - FechaRegistro, Activo
  - Método `ObtenerNombreCompleto()`
- Implementan el método abstracto `ObtenerRol()`

**Beneficios:**
- Reutilización de código
- Polimorfismo
- Mantenimiento simplificado

### 2. Encapsulamiento (Encapsulation)
Implementado en múltiples niveles:

#### En Persona:
```csharp
private string _nombre;  // Campo privado

public string Nombre     // Propiedad pública con validación
{
    get => _nombre;
    set
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("El nombre no puede estar vacío");
        _nombre = value.Trim();
    }
}
```

#### En Estudiante:
- `_matricula`: Campo privado con validación
- `ActualizarPromedio()`: Método que valida rango 0-10
- `PuedeInscribirse()`: Encapsula lógica de negocio

#### En Profesor:
- `_salario`: Campo privado con setter privado
- `EstablecerSalario()`: Método público controlado
- `ObtenerTitulo()`: Método privado auxiliar

#### En Asignatura:
- `_cupoMaximo`: Validación de valor positivo
- `TieneCuposDisponibles()`: Lógica encapsulada

#### En Inscripcion:
- Propiedades con setter privado (Id, Estado, FechaInscripcion)
- Métodos públicos para cambios de estado controlados
- Validaciones en cada método de transición

### 3. Abstracción (Abstraction)
- `Persona` es una clase abstracta que define la estructura común
- Método abstracto `ObtenerRol()` debe ser implementado por clases derivadas
- Oculta detalles de implementación específicos

### 4. Polimorfismo (Polymorphism)
- `ObtenerNombreCompleto()` es virtual y sobrescrito en:
  - `Estudiante`: Incluye matrícula
  - `Profesor`: Incluye título académico y número de empleado
- `ObtenerRol()` tiene implementaciones diferentes en cada clase derivada

---

## Relaciones Entre Entidades

### Relación Uno a Muchos (1:N)

1. **Profesor → Asignatura**
   - Un profesor puede impartir múltiples asignaturas
   - Una asignatura es impartida por un profesor

2. **Estudiante → Inscripcion**
   - Un estudiante puede tener múltiples inscripciones
   - Una inscripción pertenece a un estudiante

3. **Asignatura → Inscripcion**
   - Una asignatura puede tener múltiples inscripciones
   - Una inscripción corresponde a una asignatura

### Relación Muchos a Muchos (N:M)
- **Estudiante ↔ Asignatura**
  - A través de la entidad `Inscripcion`
  - Un estudiante puede inscribirse en múltiples asignaturas
  - Una asignatura puede tener múltiples estudiantes

---

## Validaciones y Reglas de Negocio

### En Persona
- ✅ Nombre y apellido no pueden estar vacíos
- ✅ Email debe contener "@"
- ✅ Todos los valores se normalizan (trim, lowercase para email)

### En Estudiante
- ✅ Matrícula es única y obligatoria
- ✅ Promedio entre 0 y 10
- ✅ Créditos no negativos
- ✅ Límite de 24 créditos por período

### En Profesor
- ✅ Número de empleado único y obligatorio
- ✅ Salario no negativo
- ✅ Máximo 4 asignaturas activas
- ✅ Grado académico válido

### En Asignatura
- ✅ Código único y obligatorio
- ✅ Créditos > 0
- ✅ Cupo máximo > 0
- ✅ Control de cupos disponibles

### En Inscripcion
- ✅ Estados controlados mediante métodos
- ✅ Transiciones de estado validadas
- ✅ Calificación entre 0 y 10
- ✅ Motivo obligatorio para rechazo/cancelación

---

## Ventajas del Diseño

1. **Mantenibilidad:** Código organizado y fácil de mantener
2. **Escalabilidad:** Fácil agregar nuevos tipos de personas (ej: Administrativo)
3. **Seguridad:** Datos protegidos mediante encapsulamiento
4. **Claridad:** Responsabilidades bien definidas
5. **Testabilidad:** Métodos aislados fáciles de probar
6. **Reutilización:** Código común centralizado en clase base

---

## Patrones de Diseño Aplicados

1. **Repository Pattern:** Acceso a datos abstraído
2. **Unit of Work:** Transacciones coordinadas
3. **Domain-Driven Design:** Entidades ricas con lógica de negocio
4. **State Pattern:** Gestión de estados en Inscripcion
5. **Template Method:** ObtenerNombreCompleto() virtual

---

## Archivos Relacionados

- `Domain/Entities/Persona.cs`
- `Domain/Entities/Estudiante.cs`
- `Domain/Entities/Profesor.cs`
- `Domain/Entities/Asignatura.cs`
- `Domain/Entities/Inscripcion.cs`
