
Especificaciones Técnicas: Proyecto TaskOps
1. Arquitectura y Stack
Framework: .NET 8.0 (C# 12).

Tipo de Proyecto: Web API con Controllers (no Minimal APIs para los endpoints de negocio, solo para configuración inicial).

Persistencia: En memoria (Singleton Service con ConcurrentDictionary).

Documentación: Swagger/OpenAPI (habilitado siempre).

2. Estructura de la Solución (Folder Structure)
El código generado debe seguir estrictamente este orden:

TaskOps.Api

/Models: Entidades de dominio y DTOs (Records).

/Services: Lógica de persistencia en memoria.

/Controllers: Endpoints de la API.

Program.cs: Configuración de servicios y middleware.

TaskOps.Tests

/IntegrationTests: Clases de prueba xUnit.

3. Reglas de Implementación
Cero omisiones: No usar comentarios tipo // ... resto del código. Generar el archivo completo con todos los using necesarios.

Validación de Datos: Usar Data Annotations en los DTOs para las reglas (MinLength, MaxLength, Range).

Manejo de Errores: Todos los endpoints deben devolver respuestas consistentes. Si hay un error de validación, devolver el formato: {"error": "Datos inválidos", "detalles": [...]}.

Inyección de Dependencias: El servicio de tareas debe registrarse como Singleton.

4. Contratos de Datos (Entidad Tarea)
Id: GUID.

Titulo: string (3-60 chars).

Descripcion: string (opcional, max 200).

Prioridad: int (1-5).

Estado: enum o string validado (Pendiente, EnProgreso, Resuelta).

CreadaEn: DateTime.

5. Endpoints Requeridos (Prefijo /api/)
GET /api/health -> Status 200 OK.

POST /api/tareas -> 201 Created con Location.

GET /api/tareas -> Con filtros por estado/prioridad y orden.

GET /api/tareas/{id} -> 200 o 404.

PUT /api/tareas/{id} -> Actualización parcial (desc/prio/estado).

DELETE /api/tareas/{id} -> 204 o 404.

6. Requisitos de documentación (Swagger)
● Swagger debe estar habilitado y accesible en /swagger.
● Debe mostrar endpoints, modelos y tipos de datos.
● Incluye al menos una descripción o agrupación (tags) para mejorar la lectura.


7. Pruebas automatizadas (xUnit) – mínimo 6
Deben ser pruebas de integración levantando la API en memoria. Deben cubrir como mínimo:
● Health devuelve 200 y status ok.
● Crear tarea válida devuelve 201 y contiene Id.
● Crear tarea inválida devuelve 400 y contiene detalles.
● Obtener tarea inexistente devuelve 404.
● PUT actualiza y luego GET refleja el cambio.
● DELETE elimina y luego GET devuelve 404.


/* PROYECTO TASKOPS */
/*


1. Contexto
Una empresa ficticia necesita un microservicio interno llamado TaskOps para registrar y
gestionar tareas de operación (incidentes menores, checklist de mantenimiento y recordatorios
críticos). El backend será consumido por un panel web más adelante, por lo que debe ser
consistente, validado y demostrable.

2. Objetivo demostrable
Al finalizar, debes ser capaz de demostrar que tu API:
● Responde por HTTP local (Kestrel).
● Expone endpoints CRUD para la entidad Tarea.
● Valida datos de entrada y devuelve errores claros.
● Entrega códigos HTTP correctos (201, 200, 204, 400, 404).
● Tiene documentación interactiva en /swagger.
● Tiene pruebas de integración y pasan


3. Reglas del juego
3.1 Estructura obligatoria
● La solución debe contener 2 proyectos: TaskOps.Api y TaskOps.Tests.
● Las rutas deben respetarse exactamente (incluye /api/...).
3.2 Prototipado
● Se permite persistencia en memoria (por ejemplo, diccionario concurrente). No se exige
base de datos real.

4. Requisitos funcionales (Entidad Tarea)
La entidad Tarea debe incluir como mínimo:
● Id (GUID).
● Titulo (string).
● Descripcion (string opcional).
● Prioridad (int 1–5).
● Estado (por ejemplo: Pendiente, EnProgreso, Resuelta).
● CreadaEn (fecha/hora).
Sugerencia: usa record para DTOs y modelos, separando entrada (sin Id) y salida (con Id).
*/