# Evidencia de Desarrollo - TaskOps

Este documento registra la evidencia de los hitos alcanzados durante el desarrollo del proyecto.

## Hito 1: Arquitectura y Modelos

### Estructura de Proyecto
Se estableció la siguiente estructura de directorios:
- `TaskOps.Api/Models`: Entidades y DTOs.
- `TaskOps.Api/Services`: Lógica de negocio.
- `TaskOps.Api/Controllers`: Endpoints.

### Entidad Tarea
Se implementó la clase `Tarea` con las validaciones requeridas:
```csharp
public class Tarea
{
    public Guid Id { get; set; }
    [MinLength(3), MaxLength(60)]
    public string Titulo { get; set; }
    [Range(1, 5)]
    public int Prioridad { get; set; }
    public EstadoTarea Estado { get; set; }
    // ...
}
```

## Hito 2: Servicios y Endpoints

### Servicio en Memoria
Se implementó `TareaService` utilizando `ConcurrentDictionary` para garantizar la seguridad en entornos concurrentes.

### Endpoints Implementados
- **POST /api/tareas**: Implementado en `TareasController`. Valida DTOs y devuelve 201 Created.
- **GET /api/tareas**: Soporta filtros por `prioridad` y `estado`, y ordenamiento por `prioridad` o `fecha`.
- **PUT /api/tareas/{id}**: Permite actualizaciones parciales.
- **Manejo de Errores**: Se suprimió el filtro por defecto de `ModelState` en `Program.cs` para devolver errores con el formato `{"error": "Datos inválidos", "detalles": [...]}`.

## Hito 3: Documentación
Se generaron los archivos `README.md`, `EVIDENCIA.md` e `IA.md` para cumplir con los requisitos de entrega y documentación del proceso.

## Hito 4: Pruebas de Integración y Swagger

### Proyecto de Pruebas
Se creó el proyecto `TaskOps.Tests` utilizando **xUnit** y `Microsoft.AspNetCore.Mvc.Testing`.

### Pruebas Implementadas
Se verificaron los siguientes escenarios de integración con éxito:
1.  **Health Check**: Verifica estado 200 OK y cuerpo `{ status = "ok" }`.
2.  **Crear Tarea Válida**: Verifica estado 201 Created y retorno de ID.
3.  **Crear Tarea Inválida**: Verifica estado 400 Bad Request y estructura de error detallada.
4.  **Obtener Tarea Inexistente**: Verifica estado 404 Not Found.
5.  **Flujo Actualización**: Crea -> Actualiza -> Verifica persistencia (200 OK).
6.  **Flujo Eliminación**: Crea -> Elimina (204) -> Verifica eliminación (404).

### Swagger
Se verificó la configuración en `Program.cs`:
- `builder.Services.AddSwaggerGen()`
- `app.UseSwagger()`
- `app.UseSwaggerUI()`
Disponible en `/swagger` en entorno de desarrollo.

## Hito 5: Revisión Final y Cumplimiento

### Checklist de Requerimientos
- [x] **Endpoints Obligatorios**:
  - GET /api/health (Ok)
  - POST /api/tareas (Validado)
  - GET /api/tareas/{id} (Ok/404)
  - GET /api/tareas (Filtros y Orden)
  - PUT /api/tareas/{id} (Ok/404/400)
  - DELETE /api/tareas/{id} (204/404)
- [x] **Swagger con Tags**: Se agregaron `[Tags("Health Check")]` y `[Tags("Gestión de Tareas")]` para mejor organización.
- [x] **Pruebas Automatizadas (xUnit)**: Se ejecutaron 6 pruebas de integración cubriendo todos los casos de uso.

### Evidencia de Ejecución de Pruebas
Salida de consola de `dotnet test`:
```text
C:\Users\brpin\...\TaskOps> dotnet test --verbosity normal
...
Ejecución de prueba para TaskOps.Tests.dll (.NETCoreApp,Version=v8.0)
...
Total tests: 6
     Passed: 6
     Failed: 0
  Skipped: 0
Duration: 1.8 s

Resumen de pruebas: total: 6, correcto: 6, errone: 0, omitido: 0.
```

### Bitácora IA
Se ha mantenido actualizado el archivo `IA.md` con los prompts y acciones relevantes.
