# Ejemplos y Casos de Uso - Inscripción de Materias

## Caso de Uso 1: Inscripción Exitosa

### Escenario
María Rodríguez (Estudiante de Ingeniería en Sistemas, 3er semestre) desea inscribirse en la materia "Base de Datos Avanzadas".

### Datos de Entrada
```json
{
  "EstudianteId": 1,
  "AsignaturaId": 5,
  "Observaciones": "Inscripción regular del semestre"
}
```

### Estado Inicial
**Estudiante:**
- Matrícula: EST-2024-001
- Nombre: María Rodríguez
- Carrera: Ingeniería en Sistemas
- Semestre: 3
- Créditos Acumulados: 45
- Promedio: 8.5
- Estado: Activo

**Asignatura:**
- Código: BD-301
- Nombre: Base de Datos Avanzadas
- Créditos: 6
- Cupo Máximo: 30
- Inscripciones Actuales: 25
- Cupos Disponibles: 5
- Profesor: Dr. Juan Pérez
- Estado: Activa

**Inscripciones Activas de María:**
1. Programación Web - 6 créditos
2. Redes de Computadoras - 6 créditos
3. Ingeniería de Software - 6 créditos

**Total Créditos Actuales:** 18 créditos

### Proceso de Validación

#### ✅ Validación 1: Estudiante
```
Consulta: SELECT * FROM Personas WHERE Id = 1
Resultado: Estudiante encontrado y activo
Estado: APROBADA
```

#### ✅ Validación 2: Asignatura
```
Consulta: SELECT * FROM Asignaturas WHERE Id = 5
Resultado: Asignatura encontrada y activa
Estado: APROBADA
```

#### ✅ Validación 3: Duplicados
```
Consulta: SELECT COUNT(*) FROM Inscripciones
          WHERE EstudianteId = 1 AND AsignaturaId = 5 AND Activa = 1
Resultado: 0 (No está inscrito)
Estado: APROBADA
```

#### ✅ Validación 4: Cupos
```
Cálculo: CuposDisponibles = 30 - 25 = 5
Verificación: 5 > 0
Estado: APROBADA (Hay cupos disponibles)
```

#### ✅ Validación 5: Créditos
```
Créditos actuales: 18
Créditos de la nueva materia: 6
Total: 18 + 6 = 24
Límite máximo: 24
Verificación: 24 <= 24
Estado: APROBADA (Dentro del límite)
```

### Resultado
```json
{
  "Id": 15,
  "Exitosa": true,
  "Mensaje": "Inscripción registrada exitosamente. Estado: Pendiente de aprobación.",
  "EstadoInscripcion": "Pendiente",
  "FechaInscripcion": "2024-10-29T10:30:00",
  "Estudiante": {
    "Id": 1,
    "Matricula": "EST-2024-001",
    "NombreCompleto": "María Rodríguez",
    "Carrera": "Ingeniería en Sistemas",
    "Semestre": 3
  },
  "Asignatura": {
    "Id": 5,
    "Codigo": "BD-301",
    "Nombre": "Base de Datos Avanzadas",
    "Creditos": 6,
    "CuposDisponibles": 4,
    "NombreProfesor": "Dr. Juan Pérez"
  }
}
```

### Registro en Base de Datos
```sql
INSERT INTO Inscripciones
(EstudianteId, AsignaturaId, FechaInscripcion, Estado, Activa, Observaciones)
VALUES
(1, 5, '2024-10-29 10:30:00', 'Pendiente', 1, 'Inscripción regular del semestre')
```

---

## Caso de Uso 2: Error - Límite de Créditos Excedido

### Escenario
Pedro Gómez intenta inscribirse en una materia adicional, pero ya tiene 21 créditos y la nueva materia tiene 6 créditos.

### Datos de Entrada
```json
{
  "EstudianteId": 2,
  "AsignaturaId": 8,
  "Observaciones": ""
}
```

### Estado Inicial
**Estudiante:**
- Matrícula: EST-2024-002
- Nombre: Pedro Gómez
- Créditos actuales inscritos: 21

**Asignatura:**
- Código: IA-401
- Nombre: Inteligencia Artificial
- Créditos: 6

### Validaciones

#### ✅ Validación 1-4: Aprobadas

#### ❌ Validación 5: Créditos
```
Créditos actuales: 21
Créditos de la nueva materia: 6
Total: 21 + 6 = 27
Límite máximo: 24
Verificación: 27 > 24
Estado: RECHAZADA
```

### Resultado
```json
{
  "Id": 0,
  "Exitosa": false,
  "Mensaje": "El estudiante excede el límite de créditos permitidos. Créditos actuales: 21, nuevos: 6, total: 27. Máximo permitido: 24.",
  "EstadoInscripcion": null,
  "FechaInscripcion": null,
  "Estudiante": null,
  "Asignatura": null
}
```

### Acción
- No se crea ningún registro en la base de datos
- La transacción se revierte automáticamente
- El estudiante recibe un mensaje explicativo

---

## Caso de Uso 3: Error - No Hay Cupos Disponibles

### Escenario
Ana López intenta inscribirse en "Desarrollo Móvil", pero la materia ya está llena.

### Datos de Entrada
```json
{
  "EstudianteId": 3,
  "AsignaturaId": 12
}
```

### Estado Inicial
**Asignatura:**
- Código: DM-302
- Nombre: Desarrollo Móvil
- Cupo Máximo: 25
- Inscripciones Activas: 25
- Cupos Disponibles: 0

### Validaciones

#### ✅ Validación 1-3: Aprobadas

#### ❌ Validación 4: Cupos
```
Cálculo: CuposDisponibles = 25 - 25 = 0
Verificación: 0 > 0
Estado: RECHAZADA (No hay cupos)
```

### Resultado
```json
{
  "Id": 0,
  "Exitosa": false,
  "Mensaje": "No hay cupos disponibles para la asignatura 'Desarrollo Móvil'. Cupos: 0/25.",
  "EstadoInscripcion": null,
  "FechaInscripcion": null
}
```

### Posibles Soluciones
1. Esperar a que otro estudiante cancele su inscripción
2. Solicitar al departamento aumentar el cupo
3. Inscribirse en un grupo alternativo (si existe)

---

## Caso de Uso 4: Error - Inscripción Duplicada

### Escenario
Carlos Martínez intenta inscribirse en "Cálculo Diferencial", pero ya está inscrito en esta materia.

### Datos de Entrada
```json
{
  "EstudianteId": 4,
  "AsignaturaId": 3
}
```

### Validaciones

#### ✅ Validación 1-2: Aprobadas

#### ❌ Validación 3: Duplicados
```
Consulta: SELECT COUNT(*) FROM Inscripciones
          WHERE EstudianteId = 4 AND AsignaturaId = 3 AND Activa = 1
Resultado: 1 (Ya está inscrito)
Estado: RECHAZADA
```

### Resultado
```json
{
  "Id": 0,
  "Exitosa": false,
  "Mensaje": "El estudiante ya está inscrito en la asignatura 'Cálculo Diferencial'.",
  "EstadoInscripcion": null
}
```

### Protección de Base de Datos
Adicionalmente, existe un índice único compuesto que previene duplicados a nivel de base de datos:
```sql
CREATE UNIQUE INDEX IX_Inscripciones_Estudiante_Asignatura
ON Inscripciones (EstudianteId, AsignaturaId)
WHERE Activa = 1
```

---

## Caso de Uso 5: Error - Estudiante Inactivo

### Escenario
Luis Torres (estudiante suspendido) intenta inscribirse en una materia.

### Datos de Entrada
```json
{
  "EstudianteId": 5,
  "AsignaturaId": 7
}
```

### Estado Inicial
**Estudiante:**
- Matrícula: EST-2023-045
- Nombre: Luis Torres
- Estado: Inactivo (Suspendido por bajo rendimiento)

### Validaciones

#### ❌ Validación 1: Estudiante
```
Consulta: SELECT * FROM Personas WHERE Id = 5
Resultado: Estudiante encontrado pero Activo = 0
Estado: RECHAZADA
```

### Resultado
```json
{
  "Id": 0,
  "Exitosa": false,
  "Mensaje": "El estudiante no está activo en el sistema. No puede realizar inscripciones.",
  "EstadoInscripcion": null
}
```

---

## Caso de Uso 6: Flujo Completo de Aprobación

### Escenario
Seguimiento completo de una inscripción desde su solicitud hasta su aprobación.

### Paso 1: Solicitud de Inscripción
```json
POST /api/inscripciones
{
  "EstudianteId": 6,
  "AsignaturaId": 10
}

Respuesta:
{
  "Id": 20,
  "Exitosa": true,
  "Mensaje": "Inscripción registrada exitosamente",
  "EstadoInscripcion": "Pendiente",
  "FechaInscripcion": "2024-10-29T11:00:00"
}
```

### Paso 2: Aprobación por el Coordinador
```json
POST /api/inscripciones/20/aprobar

Respuesta:
{
  "Id": 20,
  "Exitosa": true,
  "Mensaje": "Inscripción aprobada exitosamente",
  "EstadoInscripcion": "Aprobada",
  "FechaActualizacion": "2024-10-29T14:30:00"
}
```

### Paso 3: Registro de Calificación Final
```json
POST /api/inscripciones/20/calificacion
{
  "CalificacionFinal": 8.5
}

Respuesta:
{
  "Id": 20,
  "EstadoInscripcion": "Completada",
  "CalificacionFinal": 8.5,
  "Aprobado": true,
  "FechaActualizacion": "2024-12-15T16:00:00"
}
```

---

## Casos Especiales y Consideraciones

### Caso 7: Cancelación de Inscripción

**Solicitud:**
```json
POST /api/inscripciones/20/cancelar
{
  "Motivo": "Conflicto de horario con trabajo"
}
```

**Efecto:**
- `Estado` cambia a "Cancelada"
- `Activa` cambia a `false`
- Se libera el cupo en la asignatura
- Se reduce la carga de créditos del estudiante
- Se registra el motivo para auditoría

### Caso 8: Rechazo de Inscripción

**Solicitud:**
```json
POST /api/inscripciones/15/rechazar
{
  "MotivoRechazo": "No cumple con los prerrequisitos"
}
```

**Efecto:**
- `Estado` cambia a "Rechazada"
- `Activa` cambia a `false`
- Se registra el motivo del rechazo
- Se notifica al estudiante

---

## Métricas y Reportes

### Consulta: Inscripciones por Estado
```sql
SELECT Estado, COUNT(*) as Total
FROM Inscripciones
WHERE Activa = 1
GROUP BY Estado
```

**Resultado Ejemplo:**
| Estado     | Total |
|------------|-------|
| Pendiente  | 45    |
| Aprobada   | 320   |
| Completada | 1250  |

### Consulta: Estudiante con Más Créditos
```sql
SELECT TOP 10
    e.Matricula,
    e.Nombre + ' ' + e.Apellido as NombreCompleto,
    SUM(a.Creditos) as TotalCreditos
FROM Inscripciones i
INNER JOIN Personas e ON i.EstudianteId = e.Id
INNER JOIN Asignaturas a ON i.AsignaturaId = a.Id
WHERE i.Activa = 1
  AND i.Estado IN ('Pendiente', 'Aprobada')
  AND e.TipoPersona = 'Estudiante'
GROUP BY e.Matricula, e.Nombre, e.Apellido
ORDER BY TotalCreditos DESC
```

### Consulta: Asignaturas con Mayor Demanda
```sql
SELECT
    a.Codigo,
    a.Nombre,
    a.CupoMaximo,
    COUNT(i.Id) as Inscritos,
    (CAST(COUNT(i.Id) as FLOAT) / a.CupoMaximo * 100) as PorcentajeOcupacion
FROM Asignaturas a
LEFT JOIN Inscripciones i ON a.Id = i.AsignaturaId AND i.Activa = 1
WHERE a.Activa = 1
GROUP BY a.Codigo, a.Nombre, a.CupoMaximo
ORDER BY PorcentajeOcupacion DESC
```

---

## Validaciones Adicionales Recomendadas (Futuras)

### 1. Prerrequisitos
```csharp
// Validar que el estudiante haya aprobado las materias prerrequisito
var prerrequisitos = await _asignaturaRepository
    .GetPrerrequisitosAsync(asignaturaId);

foreach (var prereq in prerrequisitos)
{
    var aprobado = await _inscripcionRepository
        .EstudianteAproboAsignaturaAsync(estudianteId, prereq.Id);

    if (!aprobado)
    {
        return Error($"Debe aprobar {prereq.Nombre} antes de inscribirse");
    }
}
```

### 2. Conflicto de Horarios
```csharp
// Validar que no haya conflicto de horarios
var horarioNuevo = asignatura.Horario;
var inscripcionesActivas = await _inscripcionRepository
    .GetInscripcionesActivasConHorarioAsync(estudianteId);

foreach (var insc in inscripcionesActivas)
{
    if (horarioNuevo.TieneConflictoCon(insc.Asignatura.Horario))
    {
        return Error($"Conflicto de horario con {insc.Asignatura.Nombre}");
    }
}
```

### 3. Restricciones de Semestre
```csharp
// Validar que la asignatura sea del semestre adecuado
if (asignatura.SemestreRequerido != estudiante.Semestre)
{
    // Permitir solo si es materia de regularización
    if (!asignatura.PermiteRegularizacion)
    {
        return Error($"Esta materia es para {asignatura.SemestreRequerido} semestre");
    }
}
```

---

## Conclusiones

El sistema de inscripción implementa:

✅ **5 validaciones críticas** antes de crear una inscripción
✅ **Transacciones ACID** para garantizar consistencia de datos
✅ **Máquina de estados** para el ciclo de vida de la inscripción
✅ **Auditoría completa** con fechas y motivos de cambios
✅ **Prevención de duplicados** a nivel de aplicación y base de datos
✅ **Límites de créditos** para evitar sobrecarga académica
✅ **Control de cupos** para respetar capacidad de aulas

El sistema está preparado para manejar escenarios exitosos y de error de forma robusta y consistente.
