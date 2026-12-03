using CitasMedicas.Api.Models;

namespace CitasMedicas.Api.Services;

/// <summary>Consulta de médicos (datos de prueba en memoria).</summary>
public interface IMedicoService
{
    IEnumerable<Medico> ObtenerTodos();
    Medico ObtenerPorId(int id);
}
