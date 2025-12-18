using System.Collections.Concurrent;
using TaskOps.Api.Models;

namespace TaskOps.Api.Services;

public class TareaService : ITareaService
{
    private readonly ConcurrentDictionary<Guid, Tarea> _tareas = new();

    public IEnumerable<Tarea> GetAll(EstadoTarea? estado, int? prioridad)
    {
        var query = _tareas.Values.AsEnumerable();

        if (estado.HasValue)
        {
            query = query.Where(t => t.Estado == estado.Value);
        }

        if (prioridad.HasValue)
        {
            query = query.Where(t => t.Prioridad == prioridad.Value);
        }

        return query;
    }

    public Tarea? GetById(Guid id)
    {
        _tareas.TryGetValue(id, out var tarea);
        return tarea;
    }

    public Tarea Create(CreateTareaDto dto)
    {
        var tarea = new Tarea
        {
            Id = Guid.NewGuid(),
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            Prioridad = dto.Prioridad,
            Estado = dto.Estado,
            CreadaEn = DateTime.UtcNow
        };

        _tareas.TryAdd(tarea.Id, tarea);
        return tarea;
    }

    public Tarea? Update(Guid id, UpdateTareaDto dto)
    {
        if (!_tareas.TryGetValue(id, out var existingTarea))
        {
            return null;
        }

        // We create a new object or update the existing one safely.
        // Since it's a ConcurrentDictionary, we can just update the properties providing we are careful,
        // but replacing the object is also an option if we treat it as immutable.
        // For simplicity in this object-reference model:
        
        existingTarea.Descripcion = dto.Descripcion;
        existingTarea.Prioridad = dto.Prioridad;
        existingTarea.Estado = dto.Estado;

        return existingTarea;
    }

    public bool Delete(Guid id)
    {
        return _tareas.TryRemove(id, out _);
    }
}
