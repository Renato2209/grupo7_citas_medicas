using CitasMedicas.Api.Models;

namespace CitasMedicas.Api.Services;

/// <summary>Consulta de pacientes (datos de prueba en memoria).</summary>
public interface IPacienteService
{
    IEnumerable<Paciente> ObtenerTodos();
    Paciente ObtenerPorId(int id);
}
