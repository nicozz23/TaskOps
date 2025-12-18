using System.ComponentModel.DataAnnotations;

namespace TaskOps.Api.Models;

public class Tarea
{
    public Guid Id { get; set; }

    [MinLength(3)]
    [MaxLength(60)]
    public string Titulo { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Descripcion { get; set; }

    [Range(1, 5)]
    public int Prioridad { get; set; }

    public EstadoTarea Estado { get; set; }

    public DateTime CreadaEn { get; set; }
}
