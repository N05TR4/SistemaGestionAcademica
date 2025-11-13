# Índice de Diagramas - Sistema de Gestión Académica

Este directorio contiene toda la documentación visual del sistema, incluyendo diagramas de clases y de secuencia que ilustran el funcionamiento del Sistema de Gestión Académica.

## 📊 Diagrama de Clases

### [DiagramaClases.md](DiagramaClases.md)
**Descripción:** Diagrama UML completo que muestra la estructura de clases del sistema.

**Características destacadas:**
- ✅ **Herencia:** Clase base `Persona` con clases derivadas `Estudiante` y `Profesor`
- ✅ **Encapsulamiento:** Campos privados con validación en propiedades
- ✅ **Abstracción:** Métodos abstractos y virtuales
- ✅ **Polimorfismo:** Implementaciones específicas en clases derivadas
- ✅ **Relaciones:** 1:N y N:M entre entidades

**Formatos disponibles:**
- Mermaid (visualización en GitHub/Markdown)
- PlantUML (archivo `.puml` para herramientas especializadas)

**Puntos clave:**
```
Persona (abstracta)
├── Estudiante
│   └── Inscripciones (1:N)
└── Profesor
    └── Asignaturas (1:N)

Asignatura
└── Inscripciones (1:N)

Inscripcion (N:M entre Estudiante y Asignatura)
├── EstadoInscripcion (enum)
└── Validaciones de negocio
```

---

## 🔄 Diagramas de Secuencia

### 1. [InscripcionMaterias_DiagramaSecuencia.md](InscripcionMaterias_DiagramaSecuencia.md)
**Proceso:** Inscripción de un estudiante en una asignatura

**Flujo del proceso:**
1. ✅ Validación de estudiante (existencia y estado activo)
2. ✅ Validación de asignatura (existencia y estado activo)
3. ✅ Verificación de inscripción duplicada
4. ✅ Control de cupos disponibles
5. ✅ Validación de límite de créditos (máximo 24)
6. ✅ Creación de inscripción en estado "Pendiente"
7. ✅ Persistencia en base de datos con transacción

**Componentes involucrados:**
- `InscripcionesController`
- `InscripcionService`
- `UnitOfWork`
- `EstudianteRepository`
- `AsignaturaRepository`
- `InscripcionRepository`
- Base de Datos

**Estados:**
- Inicial: Sin inscripción
- Final: Inscripción en estado `Pendiente`

**Reglas de negocio:**
- Máximo 24 créditos por período
- Cupo máximo por asignatura
- Sin inscripciones duplicadas
- Solo estudiantes y asignaturas activos

---

### 2. [AprobacionInscripcion_DiagramaSecuencia.md](AprobacionInscripcion_DiagramaSecuencia.md)
**Proceso:** Aprobación de una inscripción pendiente

**Flujo del proceso:**
1. ✅ Obtener inscripción completa con datos relacionados
2. ✅ Validar que el estado sea "Pendiente"
3. ✅ Cambiar estado a "Aprobada"
4. ✅ Actualizar fecha de modificación
5. ✅ Persistir cambios con transacción

**Componentes involucrados:**
- `InscripcionesController`
- `InscripcionService`
- `UnitOfWork`
- `InscripcionRepository`
- Entidad `Inscripcion`
- Base de Datos

**Estados:**
- Inicial: `Pendiente`
- Final: `Aprobada`

**Método clave:**
```csharp
inscripcion.Aprobar() // Método encapsulado en la entidad
```

**Validaciones:**
- Solo inscripciones en estado "Pendiente" pueden ser aprobadas
- Uso de transacciones para garantizar atomicidad

---

### 3. [AsignacionCalificaciones_DiagramaSecuencia.md](AsignacionCalificaciones_DiagramaSecuencia.md)
**Proceso:** Asignación de calificación final a una inscripción

**Flujo del proceso:**
1. ✅ Mostrar formulario de calificación
2. ✅ Validar que la inscripción exista
3. ✅ Validar que el estado sea "Aprobada"
4. ✅ Validar rango de calificación (0-10)
5. ✅ Establecer calificación final
6. ✅ Cambiar estado a "Completada"
7. ✅ Actualizar promedio del estudiante (opcional)
8. ✅ Persistir cambios

**Componentes involucrados:**
- `InscripcionesController`
- `InscripcionRepository`
- `UnitOfWork`
- Entidad `Inscripcion`
- Entidad `Estudiante` (para actualizar promedio)
- Base de Datos

**Estados:**
- Inicial: `Aprobada`
- Final: `Completada`

**Método clave:**
```csharp
inscripcion.EstablecerCalificacionFinal(decimal calificacion)
```

**Validaciones:**
- Solo inscripciones "Aprobadas" pueden recibir calificación
- Calificación debe estar entre 0.0 y 10.0
- Calificación aprobatoria: ≥ 6.0

---

## 📝 Máquina de Estados - Inscripción

Todos los diagramas de secuencia trabajan con el siguiente flujo de estados:

```
      [Crear Inscripción]
              ↓
      ┌─────────────┐
      │  Pendiente  │ ◄─── Diagrama: InscripcionMaterias
      └──────┬──────┘
             │
      ┌──────┴──────┐
      │             │
      ↓             ↓
 ┌─────────┐   ┌──────────┐
 │Aprobada │   │Rechazada │ ◄─── Diagrama: AprobacionInscripcion
 └────┬────┘   └──────────┘
      │
      │  [Calificar]
      ↓
 ┌────────────┐
 │ Completada │ ◄─── Diagrama: AsignacionCalificaciones
 └────────────┘

 [Cancelar desde Pendiente o Aprobada]
      ↓
 ┌───────────┐
 │ Cancelada │
 └───────────┘
```

---

## 🎯 Principios de POO Demostrados

Todos los diagramas muestran la aplicación de:

### 1. Encapsulamiento
- Métodos de cambio de estado encapsulados en entidades
- Validaciones internas en cada método
- Ejemplos:
  - `inscripcion.Aprobar()`
  - `inscripcion.EstablecerCalificacionFinal(decimal)`
  - `estudiante.PuedeInscribirse()`

### 2. Abstracción
- Servicios ocultan complejidad al controller
- Repositorios abstraen acceso a datos
- UnitOfWork coordina transacciones

### 3. Responsabilidad Única
- Cada componente tiene una responsabilidad clara
- Controller: Maneja HTTP
- Service: Lógica de negocio
- Repository: Acceso a datos
- Entidad: Validaciones de dominio

### 4. Validación en Múltiples Capas
- **Entidad:** Validaciones de dominio
- **Servicio:** Validaciones de negocio
- **Controller:** Validaciones de presentación

---

## 🔧 Cómo Visualizar los Diagramas

### Opción 1: GitHub/GitLab
Los diagramas en formato Mermaid se visualizan automáticamente al abrir los archivos `.md`

### Opción 2: Visual Studio Code
Instalar extensión "Markdown Preview Mermaid Support"
1. Abrir archivo `.md`
2. Ctrl+Shift+V para preview

### Opción 3: PlantUML
Para archivos `.puml`:
1. Instalar PlantUML
2. Usar extensión de VS Code "PlantUML"
3. Alt+D para preview

### Opción 4: Herramientas Online
- **Mermaid:** https://mermaid.live/
- **PlantUML:** https://www.plantuml.com/plantuml/

---

## 📚 Documentación Adicional

### Archivos Relacionados
- **Entidades:** `../Domain/Entities/*.cs`
- **Servicios:** `../Application/Services/*.cs`
- **Repositorios:** `../Data/Repositories/*.cs`
- **Controladores:** `../Controllers/*.cs`

### Códigos de Referencia
Cada diagrama incluye referencias a:
- Métodos específicos (ej: `InscripcionService.cs:33`)
- Líneas de código relevantes
- Consultas SQL generadas

---

## 🎓 Casos de Uso

### Escenario 1: Inscripción Completa
1. Ver: `InscripcionMaterias_DiagramaSecuencia.md`
2. Ver: `AprobacionInscripcion_DiagramaSecuencia.md`
3. Ver: `AsignacionCalificaciones_DiagramaSecuencia.md`

### Escenario 2: Inscripción Rechazada
1. `InscripcionMaterias_DiagramaSecuencia.md`
2. `AprobacionInscripcion_DiagramaSecuencia.md` (flujo de rechazo)

### Escenario 3: Validación de Cupos
Ver sección "Validación 4" en `InscripcionMaterias_DiagramaSecuencia.md`

---

## 📊 Comparación de Procesos

| Característica | Inscripción | Aprobación | Calificación |
|---------------|-------------|------------|--------------|
| **Complejidad** | Alta (5 validaciones) | Media | Media |
| **Transacción** | Sí (Begin/Commit) | Sí | No (simple update) |
| **Estado inicial** | - | Pendiente | Aprobada |
| **Estado final** | Pendiente | Aprobada | Completada |
| **Reversible** | Cancelar | No* | No* |
| **Requiere datos** | Estudiante + Asignatura | Solo ID | ID + Calificación |

*En implementación actual. Podría agregarse funcionalidad.

---

## 🚀 Próximos Diagramas Sugeridos

1. **Diagrama de Componentes:** Arquitectura del sistema
2. **Diagrama de Despliegue:** Infraestructura
3. **Diagrama de Actividades:** Flujo completo del estudiante
4. **Diagrama de Casos de Uso:** Actores y funcionalidades
5. **Diagrama ER (Entidad-Relación):** Modelo de base de datos

---

## 📞 Soporte

Para preguntas sobre los diagramas o aclaraciones técnicas, consultar:
- [README principal](../README.md)
- Código fuente en `../`
- Comentarios en los archivos de servicio

---

**Última actualización:** 2025-11-05
