using System.ComponentModel.DataAnnotations;

namespace TaskOps.Api.Models;

public record CreateTareaDto(
    [Required] [MinLength(3)] [MaxLength(60)] string Titulo,
    [MaxLength(200)] string? Descripcion,
    [Range(1, 5)] int Prioridad,
    EstadoTarea Estado
);

public record UpdateTareaDto(
    [MaxLength(200)] string? Descripcion,
    [Range(1, 5)] int Prioridad,
    EstadoTarea Estado
);
