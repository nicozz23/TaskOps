using TaskOps.Api.Models;

namespace TaskOps.Api.Services;

public interface ITareaService
{
    IEnumerable<Tarea> GetAll(EstadoTarea? estado, int? prioridad);
    Tarea? GetById(Guid id);
    Tarea Create(CreateTareaDto dto);
    Tarea? Update(Guid id, UpdateTareaDto dto);
    bool Delete(Guid id);
}
