using Microsoft.AspNetCore.Mvc;
using TaskOps.Api.Models;
using TaskOps.Api.Services;

namespace TaskOps.Api.Controllers;

[ApiController]
[Route("api/tareas")]
[Tags("Gestión de Tareas")]
public class TareasController : ControllerBase
{
    private readonly ITareaService _tareaService;

    public TareasController(ITareaService tareaService)
    {
        _tareaService = tareaService;
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateTareaDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new { error = "Datos inválidos", detalles = errors });
        }

        var tarea = _tareaService.Create(dto);
        return CreatedAtAction(nameof(GetById), new { id = tarea.Id }, tarea);
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] EstadoTarea? estado, [FromQuery] int? prioridad, [FromQuery] string? sortBy)
    {
        var tareas = _tareaService.GetAll(estado, prioridad);

        if (!string.IsNullOrEmpty(sortBy))
        {
            if (sortBy.Equals("prioridad", StringComparison.OrdinalIgnoreCase))
            {
                tareas = tareas.OrderBy(t => t.Prioridad);
            }
            else if (sortBy.Equals("fecha", StringComparison.OrdinalIgnoreCase))
            {
                tareas = tareas.OrderBy(t => t.CreadaEn);
            }
            else if (sortBy.Equals("fecha_desc", StringComparison.OrdinalIgnoreCase))
            {
                tareas = tareas.OrderByDescending(t => t.CreadaEn);
            }
        }

        return Ok(tareas);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        var tarea = _tareaService.GetById(id);
        if (tarea == null)
        {
            return NotFound(new { detail = "Tarea no encontrada" });
        }
        return Ok(tarea);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, [FromBody] UpdateTareaDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { error = "Datos inválidos" });
        }

        var updatedTarea = _tareaService.Update(id, dto);
        if (updatedTarea == null)
        {
            return NotFound(new { detail = "Tarea no encontrada" });
        }

        return Ok(updatedTarea);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        var deleted = _tareaService.Delete(id);
        if (!deleted)
        {
            return NotFound(new { detail = "Tarea no encontrada" });
        }

        return NoContent();
    }
}
