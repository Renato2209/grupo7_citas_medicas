[README .md](https://github.com/user-attachments/files/35927806/README.md)
# API de Gestión de Citas Médicas

API RESTful desarrollada con **C# y .NET 10** para registrar, consultar, actualizar, cancelar y eliminar las citas médicas de una clínica privada. Los datos se guardan **en memoria** (`List<T>`), sin base de datos: se pierden al detener la aplicación.

| | |
|---|---|
| **Curso** | Desarrollo de Servicios Web — Zegel |
| **Evaluación** | Evaluación parcial |
| **Docente** | Contreras Martinez Felix Rafael |
| **Grupo** | Grupo 7 |
| **Integrantes** | Arbaiza Lora Abel, Lozano Santiago Norma, Dominguez Pusari Renato, Luis Gabriel Valdez Antonio |
| **Fecha** | Diciembre de 2026 |
| **Repositorio** | https://github.com/Renato2209/grupo7_citas_medicas.git |

## Problema y objetivo

La clínica necesita organizar las citas que actualmente se solicitan y coordinan de forma manual. Este proyecto implementa una API REST para centralizar el registro, consulta, actualización, cancelación y eliminación de citas, y para validar que los pacientes y médicos existan y que los horarios no se superpongan.

La aplicación es académica y utiliza datos de prueba almacenados temporalmente en memoria. No utiliza una base de datos y no conserva los cambios al reiniciarse.

## Requisitos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- [Postman](https://www.postman.com/downloads/) (para las pruebas)
- Opcional: Visual Studio 2026 (abre `CitasMedicas.sln`) o Visual Studio Code con la extensión C# Dev Kit

## Instalación y ejecución

```bash
git clone https://github.com/Renato2209/grupo7_citas_medicas.git
cd grupo7_citas_medicas
dotnet run
```

`dotnet run` restaura los paquetes, compila y ejecuta la aplicación. Si solo se desea compilar, usar `dotnet build CitasMedicas.sln`.

La API queda disponible en `http://localhost:5080` y la documentación interactiva (Swagger) en `http://localhost:5080/swagger`.

También se puede abrir la solución `CitasMedicas.sln` en Visual Studio y ejecutar el proyecto `CitasMedicas.Api` con el perfil `http` (servidor Kestrel, no IIS Express).

El repositorio es público, por lo que el docente puede revisar el código directamente.

## Modelo de datos

- **Paciente:** identificador, nombre, DNI y edad.
- **Médico:** identificador, nombre, especialidad y número de colegiatura.
- **Cita:** identificador, paciente, médico, fecha y hora, motivo y estado. La cita contiene los objetos `Paciente` y `Medico`. Los estados disponibles son `Pendiente`, `Confirmada`, `Cancelada` y `Atendida`.

Los modelos solo representan datos: no contienen lógica de negocio.

## Estructura del proyecto

```
grupo7_citas_medicas/
├── CitasMedicas.sln          → Solución de Visual Studio
├── CitasMedicas.Api.csproj   → Proyecto de la API
├── Program.cs                → Punto de entrada: configuración y registro de dependencias
├── Controllers/   → Capa HTTP: recibe peticiones y devuelve códigos de estado
│   ├── CitasController.cs
│   ├── MedicosController.cs
│   └── PacientesController.cs
├── Services/      → Lógica de negocio (interfaz + implementación) y almacenamiento en memoria
│   ├── ICitaService.cs / CitaService.cs
│   ├── IMedicoService.cs / MedicoService.cs
│   └── IPacienteService.cs / PacienteService.cs
├── Models/        → Entidades del dominio (Cita, Paciente, Medico, EstadoCita)
├── DTOs/          → Objetos de entrada/salida con validaciones por anotaciones
├── Validation/    → Validaciones personalizadas ([FechaFutura])
├── Exceptions/    → Excepciones de negocio, Guard (único lugar donde se lanzan) y GlobalExceptionHandler
└── Postman/       → Colección de pruebas funcionales
```

Los controladores reciben las solicitudes HTTP y delegan el trabajo a las interfaces de servicio. Cada servicio tiene una única responsabilidad: `CitaService` aplica las reglas de negocio y administra las citas, `MedicoService` administra los médicos de prueba y `PacienteService` los pacientes de prueba. Los modelos representan los datos del dominio y los DTOs definen los formatos de entrada y salida de la API. `GlobalExceptionHandler` convierte las excepciones en respuestas de error uniformes.

Flujo principal: `Controller → ICitaService / IMedicoService / IPacienteService → List<T>`. Los controladores no contienen lógica de negocio.

## Endpoints

| Método | Ruta | Descripción | Respuestas |
|--------|------|-------------|------------|
| GET | `/api/citas?medicoId=&fecha=` | Lista citas (filtros opcionales) | 200 |
| GET | `/api/citas/{id}` | Obtiene una cita | 200, 404 |
| POST | `/api/citas` | Registra una cita | 201, 400, 404, 409 |
| PUT | `/api/citas/{id}` | Actualiza una cita | 200, 400, 404, 409 |
| PATCH | `/api/citas/{id}/cancelar` | Cancela una cita (cambia su estado) | 200, 400, 404 |
| DELETE | `/api/citas/{id}` | Elimina una cita | 204, 404 |
| GET | `/api/medicos` | Lista médicos (datos de prueba) | 200 |
| GET | `/api/medicos/{id}` | Obtiene un médico | 200, 404 |
| GET | `/api/medicos/{id}/citas` | Agenda de un médico | 200, 404 |
| GET | `/api/pacientes` | Lista pacientes (datos de prueba) | 200 |
| GET | `/api/pacientes/{id}` | Obtiene un paciente | 200, 404 |
| GET | `/api/pacientes/{id}/citas` | Historial de citas de un paciente | 200, 404 |

### Ejemplo: crear una cita

`POST /api/citas` (la fecha debe ser futura)

```json
{
  "pacienteId": 1,
  "medicoId": 2,
  "fechaHora": "2026-12-10T09:30:00",
  "motivo": "Control pediátrico"
}
```

Respuesta `201 Created`:

```json
{
  "id": 1,
  "pacienteId": 1,
  "paciente": "Ana Torres",
  "medicoId": 2,
  "medico": "Dra. María Quispe",
  "especialidad": "Pediatría",
  "fechaHora": "2026-12-10T09:30:00",
  "motivo": "Control pediátrico",
  "estado": "Pendiente"
}
```

### Ejemplo: actualizar una cita

`PUT /api/citas/1` — `estado` acepta número o texto: 0 Pendiente, 1 Confirmada, 2 Cancelada, 3 Atendida.

```json
{
  "medicoId": 2,
  "fechaHora": "2026-12-10T10:00:00",
  "motivo": "Control pediátrico",
  "estado": "Confirmada"
}
```

### Ejemplo: cancelar una cita

`PATCH /api/citas/1/cancelar` (sin cuerpo) → `200 OK` con `"estado": "Cancelada"`.

## Validaciones (anotaciones)

| Campo | Reglas |
|-------|--------|
| `pacienteId`, `medicoId` | `[Required]`, `[Range(1, int.MaxValue)]` |
| `fechaHora` | `[Required]`, `[FechaFutura]` (validación personalizada) |
| `motivo` | `[Required]`, `[StringLength(200, MinimumLength = 5)]` |
| `estado` | `[EnumDataType]` |

Reglas de negocio (en `CitaService`): el paciente y el médico deben existir; un médico no puede tener dos citas con menos de 30 minutos de diferencia; no se modifican citas atendidas o canceladas; no se cancela una cita ya cancelada o atendida.

## Manejo de errores

Los servicios solo declaran sus reglas con la clase `Guard` (`Guard.Existe`, `Guard.ReglaDeNegocio` y `Guard.SinConflicto`), que es el único lugar del proyecto donde se lanzan las excepciones. Un único manejador, `GlobalExceptionHandler`, las captura y responde con un formato uniforme (`ProblemDetails`, RFC 7807). Los servicios y controladores no usan `try/catch` ni `throw`. Los errores de validación de las anotaciones los responde automáticamente el atributo `[ApiController]`, con el detalle por campo en `errors`.

```json
{
  "title": "Recurso no encontrado",
  "status": 404,
  "detail": "No existe una cita con id 9999.",
  "instance": "/api/citas/9999"
}
```

| Origen | HTTP |
|--------|------|
| Validación de anotaciones (automática con `[ApiController]`) | 400 |
| `BusinessRuleException` | 400 |
| `NotFoundException` | 404 |
| `ConflictException` | 409 |
| Cualquier otra | 500 (mensaje genérico, detalle solo en logs) |

## Pruebas con Postman

1. Importar `Postman/CitasMedicas.postman_collection.json`.
2. Con la API en ejecución, abrir la colección → **Run collection** (ejecutar en orden).
3. La colección contiene 22 solicitudes con tests automáticos (`pm.test`) que cubren casos exitosos (200, 201, 204) y de error (400, 404, 409). La fecha de la cita se genera automáticamente (3 días a futuro).

Resultado de la ejecución en el Runner de Postman: **22 solicitudes, 35 tests aprobados, 0 fallidos.**

| N.º | Solicitud | Código esperado |
|-----|-----------|-----------------|
| 01 | GET Médicos | 200 |
| 02 | GET Médico por id | 200 |
| 03 | GET Médico inexistente | 404 |
| 04 | GET Pacientes | 200 |
| 05 | GET Paciente por id | 200 |
| 06 | POST Crear cita | 201 |
| 07 | POST Horario ocupado | 409 |
| 08 | POST Validación fallida | 400 |
| 09 | POST Médico inexistente | 404 |
| 10 | GET Listar citas | 200 |
| 11 | GET Citas filtradas por médico | 200 |
| 12 | GET Cita por id | 200 |
| 13 | GET Cita inexistente | 404 |
| 14 | PUT Actualizar cita | 200 |
| 15 | GET Citas de un médico (ruta jerárquica) | 200 |
| 16 | GET Citas de un paciente (ruta jerárquica) | 200 |
| 17 | GET Citas de paciente inexistente | 404 |
| 18 | PATCH Cancelar cita | 200 |
| 19 | PATCH Cancelar de nuevo | 400 |
| 20 | PUT Modificar cita cancelada | 400 |
| 21 | DELETE Eliminar cita | 204 |
| 22 | DELETE Ya eliminada | 404 |

### Capturas de pruebas (método y respuesta obtenida)

**Crear cita correctamente** — `POST /api/citas` → `201 Created`

```json
{
  "pacienteId": 1,
  "medicoId": 2,
  "fechaHora": "2026-12-10T09:30:00",
  "motivo": "Control pediátrico"
}
```

```json
{
  "id": 1,
  "pacienteId": 1,
  "paciente": "Ana Torres",
  "medicoId": 2,
  "medico": "Dra. María Quispe",
  "especialidad": "Pediatría",
  "fechaHora": "2026-12-10T09:30:00",
  "motivo": "Control pediátrico",
  "estado": "Pendiente"
}
```

**Horario ocupado** — `POST /api/citas` (mismo médico, 15 minutos después) → `409 Conflict`

```json
{
  "title": "Conflicto de horario",
  "status": 409,
  "detail": "El médico 2 ya tiene una cita en ese horario.",
  "instance": "/api/citas"
}
```

**Datos inválidos** — `POST /api/citas` con `pacienteId` 0, fecha pasada y motivo de 3 letras → `400 Bad Request`

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Motivo": [
      "El motivo debe tener entre 5 y 200 caracteres."
    ],
    "FechaHora": [
      "La fecha y hora de la cita debe ser futura."
    ],
    "PacienteId": [
      "PacienteId debe ser mayor a 0."
    ]
  },
  "traceId": "00-1d19342624a040939195ce1c6bff8b1f-a68a0767aaea2cae-00"
}
```

**Cita inexistente** — `GET /api/citas/9999` → `404 Not Found`

```json
{
  "title": "Recurso no encontrado",
  "status": 404,
  "detail": "No existe una cita con id 9999.",
  "instance": "/api/citas/9999"
}
```

**Actualizar cita** — `PUT /api/citas/1` con nueva hora y `"estado": "Confirmada"` → `200 OK`

```json
{
  "id": 1,
  "pacienteId": 1,
  "paciente": "Ana Torres",
  "medicoId": 2,
  "medico": "Dra. María Quispe",
  "especialidad": "Pediatría",
  "fechaHora": "2026-12-10T10:00:00",
  "motivo": "Control pediátrico",
  "estado": "Confirmada"
}
```

**Cancelar cita** — `PATCH /api/citas/1/cancelar` → `200 OK`

```json
{
  "id": 1,
  "pacienteId": 1,
  "paciente": "Ana Torres",
  "medicoId": 2,
  "medico": "Dra. María Quispe",
  "especialidad": "Pediatría",
  "fechaHora": "2026-12-10T10:00:00",
  "motivo": "Control pediátrico",
  "estado": "Cancelada"
}
```

**Cancelar una cita ya cancelada** — `PATCH /api/citas/1/cancelar` → `400 Bad Request`

```json
{
  "title": "Regla de negocio incumplida",
  "status": 400,
  "detail": "La cita ya se encuentra cancelada.",
  "instance": "/api/citas/1/cancelar"
}
```

**Eliminar cita** — `DELETE /api/citas/1` → `204 No Content` (sin cuerpo)

## Roles del equipo

Nos repartimos el trabajo según las etapas del proyecto:

| Integrante | Responsabilidad |
|------------|-----------------|
| Arbaiza Lora Abel | Modelos, DTOs, servicios y almacenamiento en memoria. |
| Lozano Santiago Norma | Validaciones, reglas de negocio y manejo de excepciones. |
| Luis Gabriel Valdez Antonio | Controladores, endpoints REST e integración de la API. |
| Dominguez Pusari Renato | Pruebas en Postman, Swagger, README y documentación. |

## Conclusiones

Lo que más nos costó fue un detalle que parece menor: el tiempo de vida de los servicios. En una versión inicial el servicio de citas estaba registrado como Scoped y, al probar, las citas creadas desaparecían en la siguiente petición. Tardamos en darnos cuenta de que se creaba una lista nueva cada vez. Pasarlo a Singleton lo resolvió y nos ayudó a entender mejor cómo funciona la inyección de dependencias en .NET.

Como mejoras a futuro vemos tres: cambiar las listas por una base de datos (con las interfaces actuales el cambio sería pequeño), agregar autenticación para que cada rol vea solo lo que le corresponde, y escribir pruebas unitarias para los servicios.

## Notas

- Los datos se reinician cada vez que se detiene la aplicación.
- Datos precargados: pacientes 1–3 y médicos 1–3.
