# Bitácora de Interacción con IA

Registro de prompts utilizados y acciones generadas durante el desarrollo de TaskOps.

## Prompt 1: Configuración Inicial y Arquitectura
**Usuario:** "Hola, Estamos en un enterno de desarrollo proyecto en c# .net core 8

Necesito que hagas todo en base al archivo Arquitecture.md , básate siempre en aquellas instrucciones.

Comencemos, primero que todo necesito que me configures la arquitectura del proyecto, agregame el model para Tarea,
el model esta definido en el punto 4 de arquitecture.md

Termina con esta tarea primero luego continuamos
"
**Acción IA:**
- Lectura de `Arquitecture.md`.
- Creación de directorios `Models`, `Services`, `IntegrationTests`.
- Creación de `Tarea.cs` y `EstadoTarea.cs` con Data Annotations.

## Prompt 2: Creación de Endpoints y Lógica
**Usuario:** "Bien hecho, ahora continuaremos con la creacion de los endpoints,
*Favor responder todo en español*

5. Endpoints obligatorios (rutas exactas)
A) Salud del servicio
● GET /api/health → 200 OK con { "status": "ok" }
B) Crear tarea
● POST /api/tareas
● Validación: titulo 3–60, descripcion max 200, prioridad 1–5, estado dentro del set permitido.
● Si válido: 201 Created, devuelve la tarea creada con Id y un Location apuntando al recurso.
● Si inválido: 400 BadRequest con estructura { "error": "Datos inválidos", "detalles": [ ... ] }.
C) Obtener por Id
● GET /api/tareas/{id}
● Si existe: 200 OK con la tarea.
● Si no existe: 404 NotFound con { "detail": "Tarea no encontrada" }.
D) Listar con filtros
● GET /api/tareas
● Debe soportar al menos 2 filtros por query string (ej: estado y prioridad).
● Puede incluir orden (por prioridad o fecha).
E) Actualizar
● PUT /api/tareas/{id}
● Solo puede actualizar: descripcion, prioridad y estado.
● Si Id no existe: 404.
● Si datos inválidos: 400.
● Si ok: 200 con tarea actualizada.
F) Eliminar
● DELETE /api/tareas/{id}
● Si existe: 204 No Content.
● Si no existe: 404 NotFound con { "detail": "Tarea no encontrada" }.

recuerda crearlos en un nuevo controller, además:

Las rutas deben respetarse exactamente (incluye /api/...)."


**Acción IA:**
- Creación de DTOs (`CreateTareaDto`, `UpdateTareaDto`).
- Implementación de `ITareaService` y `TareaService` (Singleton).
- Creación de `HealthController` y `TareasController`.
- Configuración de `Program.cs` para inyección de dependencias y personalización de respuestas de error (suppress `ModelState` filter).

## Prompt 3: Documentación del Proyecto
**Usuario:** "Perfecto, antes de continuar ayudame con lo siguiente:

- Documenta cada hito en README.md y EVIDENCIA.md
- Mantén una bitácora IA.md con mínimo 6 prompts, indicando qué generaste y qué correcciones humanas se realizaron

Favor comienza con lo hecho anteriormente."
**Acción IA:**
- Generación de `README.md` con descripción y estado del proyecto.
- Generación de `EVIDENCIA.md` con detalles técnicos de los hitos.
- Generación de `IA.md` (este archivo) registrando los prompts.

## Prompt 4: Pruebas Automatizadas y Documentación
**Usuario:** "Perfecto ahora avanzamos al siguiente paso, Pruebas automatizadas xUnit
Agregue nuevos puntos en el archivo arquitecture.md, analiza los puntos 6 y 7
y creame TaskOps.Tests.
Junto a los tests requeridos"

**Acción IA:**
- Creación de plan de pruebas.
- Pregunta si esta correcto y seguir con el siguiente hito.

## Prompt 5: Pruebas Automatizadas y Documentación
**Usuario:** *Analizé el plan de pruebas y al estar correcto le dije*, "Si esta correcto, recuerda agregar las evidencias y los prompt a la bitacora ia.md"

**Acción IA:**
- Creación de proyecto `TaskOps.Tests`.
- Configuración de `Program.cs` como `partial class` para visibilidad en tests.
- Implementación de `TareasIntegrationTests.cs` usando `WebApplicationFactory`.
- Ejecución exitosa de 6 pruebas de integración cubriendo flujos positivos y negativos.
- Actualización de bitácoras `EVIDENCIA.md` e `IA.md`.

## Prompt 6: (Pendiente)
**Usuario** "Perfecto, ahora hagamos un repaso completo.
¿Se cumple todo lo requerido?

8. Evidencia mínima requerida
Entrega evidencia (capturas o salidas pegadas) de:
● /swagger mostrando endpoints.
● Creación de tarea (resultado visible con Id).
● Obtención por Id (resultado).
● 404 por Id inexistente (resultado).
● Salida donde se vea que los tests pasan.
● Archivo IA.md con bitácora de IA.

7. Pruebas automatizadas (xUnit) – mínimo 6
Deben ser pruebas de integración levantando la API en memoria. Deben cubrir como mínimo:
● Health devuelve 200 y status ok.
● Crear tarea válida devuelve 201 y contiene Id.
● Crear tarea inválida devuelve 400 y contiene detalles.
● Obtener tarea inexistente devuelve 404.
● PUT actualiza y luego GET refleja el cambio.
● DELETE elimina y luego GET devuelve 404.

6. Requisitos de documentación (Swagger)
● Swagger debe estar habilitado y accesible en /swagger.
● Debe mostrar endpoints, modelos y tipos de datos.
● Incluye al menos una descripción o agrupación (tags) para mejorar la lectura."


**Acción IA:**
- Mejorar la documentación de Swagger con etiquetas
- Ejecutar pruebas de integración para generar evidencia
- Esperar la finalización de la prueba
- Eliminar el archivo UnitTest1.cs predeterminado y volver a ejecutar las pruebas
- Esperar los resultados de las pruebas
- Actualizar EVIDENCIA.md con los resultados finales
