using CitasMedicas.Api.Exceptions;
using CitasMedicas.Api.Models;

namespace CitasMedicas.Api.Services;

/// <summary>Almacena en una lista los pacientes precargados para las pruebas.</summary>
public class PacienteService : IPacienteService
{
    private readonly List<Paciente> _pacientes = new()
    {
        new(1, "Ana Torres", "45871236", 28),
        new(2, "Luis Ramírez", "70123456", 35),
        new(3, "Carla Mendoza", "41236987", 42)
    };

    public IEnumerable<Paciente> ObtenerTodos() => _pacientes;

    public Paciente ObtenerPorId(int id) =>
        Guard.Existe(_pacientes.FirstOrDefault(p => p.Id == id), $"No existe un paciente con id {id}.");
}
