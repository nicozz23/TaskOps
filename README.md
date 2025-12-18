# TaskOps API

## Descripción
TaskOps es una Web API desarrollada en .NET 8 (C# 12) diseñada para la gestión de tareas. El proyecto sigue una arquitectura estricta basada en controladores, servicios y DTOs, con persistencia en memoria utilizando `ConcurrentDictionary`.

## Tecnologías
- **Framework:** .NET 8.0
- **Lenguaje:** C# 12
- **Tipo:** Web API (Controllers)
- **Persistencia:** En memoria (Singleton Service)
- **Documentación:** Swagger/OpenAPI

## Hitos del Proyecto

### 1. Configuración de Arquitectura (Completado)
- Definición de la estructura de carpetas: `Models`, `Services`, `Controllers`, `IntegrationTests`.
- Configuración de `TaskOps.Api.csproj` y `Program.cs`.

### 2. Modelado de Datos (Completado)
- Creación de la entidad `Tarea` con Data Annotations (`[Required]`, `[MinLength]`, etc.).
- Definición del Enum `EstadoTarea`.
- Creación de DTOs: `CreateTareaDto`, `UpdateTareaDto`.

### 3. Lógica de Negocio (Completado)
- Implementación de `ITareaService` y `TareaService`.
- Uso de `ConcurrentDictionary` para operaciones thread-safe.
- Registro de servicios como Singleton en Inyección de Dependencias.

### 4. API Endpoints (Completado)
- **Health Check:** `GET /api/health`
- **Tareas CRUD:**
  - `POST /api/tareas` (Creación con validación)
  - `GET /api/tareas` (Listado con filtros y ordenamiento)
  - `GET /api/tareas/{id}` (Obtención por ID)
  - `PUT /api/tareas/{id}` (Actualización parcial)
  - `DELETE /api/tareas/{id}` (Eliminación lógica/física)
- Personalización de respuestas de error (400 Bad Request) para cumplir con el formato requerido.

## Pruebas de Integración

El proyecto incluye una suite de pruebas de integración automatizadas utilizando **xUnit** y `Microsoft.AspNetCore.Mvc.Testing`.

### Cobertura
Se implementaron 6 pruebas clave que validan los principales flujos de trabajo de la API:
1.  **Health Check**: Verifica la disponibilidad del servicio.
2.  **Creación de Tarea (Éxito)**: Valida que se crea correctamente y devuelve 201.
3.  **Creación de Tarea (Error)**: Valida el manejo de errores con datos inválidos (400).
4.  **Tarea Inexistente**: Valida la respuesta 404.
5.  **Flujo de Actualización**: Verifica que los cambios persistan.
6.  **Flujo de Eliminación**: Verifica que el recurso ya no exista tras eliminarlo.

### Ejecución
Para ejecutar las pruebas, utiliza el siguiente comando en la raíz de la solución:

```bash
dotnet test
```
