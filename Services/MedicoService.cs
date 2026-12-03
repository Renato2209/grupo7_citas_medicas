using CitasMedicas.Api.Exceptions;
using CitasMedicas.Api.Models;

namespace CitasMedicas.Api.Services;

/// <summary>Almacena en una lista los médicos precargados para las pruebas.</summary>
public class MedicoService : IMedicoService
{
    private readonly List<Medico> _medicos = new()
    {
        new(1, "Dr. Jorge Salas", "Medicina General", "CMP-54120"),
        new(2, "Dra. María Quispe", "Pediatría", "CMP-48912"),
        new(3, "Dr. Pedro Vega", "Cardiología", "CMP-50377")
    };

    public IEnumerable<Medico> ObtenerTodos() => _medicos;

    public Medico ObtenerPorId(int id) =>
        Guard.Existe(_medicos.FirstOrDefault(m => m.Id == id), $"No existe un médico con id {id}.");
}
