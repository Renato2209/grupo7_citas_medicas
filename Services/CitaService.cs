using CitasMedicas.Api.DTOs;
using CitasMedicas.Api.Exceptions;
using CitasMedicas.Api.Models;

namespace CitasMedicas.Api.Services;

/// <summary>Lógica de negocio de las citas. Simula la base de datos con una lista en memoria.</summary>
public class CitaService : ICitaService
{
    private static readonly TimeSpan DuracionCita = TimeSpan.FromMinutes(30);

    private readonly IMedicoService _medicos;
    private readonly IPacienteService _pacientes;
    private readonly List<Cita> _citas = new();
    private int _siguienteId = 1;
    private readonly object _lock = new(); // la API atiende peticiones en paralelo

    public CitaService(IMedicoService medicos, IPacienteService pacientes)
    {
        _medicos = medicos;
        _pacientes = pacientes;
    }

    public IEnumerable<CitaResponseDto> ObtenerTodas(int? medicoId, DateTime? fecha)
    {
        lock (_lock)
        {
            return _citas
                .Where(c => medicoId is null || c.Medico.Id == medicoId)
                .Where(c => fecha is null || c.FechaHora.Date == fecha.Value.Date)
                .OrderBy(c => c.FechaHora)
                .Select(Mapear)
                .ToList();
        }
    }

    public IEnumerable<CitaResponseDto> ObtenerPorMedico(int medicoId)
    {
        _medicos.ObtenerPorId(medicoId); // lanza 404 si el médico no existe
        return ObtenerTodas(medicoId, null);
    }

    public IEnumerable<CitaResponseDto> ObtenerPorPaciente(int pacienteId)
    {
        _pacientes.ObtenerPorId(pacienteId); // lanza 404 si el paciente no existe
        lock (_lock)
        {
            return _citas
                .Where(c => c.Paciente.Id == pacienteId)
                .OrderBy(c => c.FechaHora)
                .Select(Mapear)
                .ToList();
        }
    }

    public CitaResponseDto ObtenerPorId(int id)
    {
        lock (_lock) return Mapear(BuscarCita(id));
    }

    public CitaResponseDto Crear(CitaCreateDto dto)
    {
        lock (_lock)
        {
            var paciente = _pacientes.ObtenerPorId(dto.PacienteId);
            var medico = _medicos.ObtenerPorId(dto.MedicoId);
            ValidarDisponibilidad(medico.Id, dto.FechaHora!.Value, null);

            var cita = new Cita(_siguienteId++, paciente, medico, dto.FechaHora.Value, dto.Motivo.Trim());
            _citas.Add(cita);
            return Mapear(cita);
        }
    }

    public CitaResponseDto Actualizar(int id, CitaUpdateDto dto)
    {
        lock (_lock)
        {
            var cita = BuscarCita(id);

            Guard.ReglaDeNegocio(
                cita.Estado is not (EstadoCita.Atendida or EstadoCita.Cancelada),
                $"No se puede modificar una cita en estado {cita.Estado}.");

            var medico = _medicos.ObtenerPorId(dto.MedicoId);
            if (dto.Estado != EstadoCita.Cancelada)
                ValidarDisponibilidad(medico.Id, dto.FechaHora!.Value, id);

            cita.Medico = medico;
            cita.FechaHora = dto.FechaHora!.Value;
            cita.Motivo = dto.Motivo.Trim();
            cita.Estado = dto.Estado;
            return Mapear(cita);
        }
    }

    public CitaResponseDto Cancelar(int id)
    {
        lock (_lock)
        {
            var cita = BuscarCita(id);

            Guard.ReglaDeNegocio(cita.Estado != EstadoCita.Atendida, "No se puede cancelar una cita que ya fue atendida.");
            Guard.ReglaDeNegocio(cita.Estado != EstadoCita.Cancelada, "La cita ya se encuentra cancelada.");

            cita.Estado = EstadoCita.Cancelada;
            return Mapear(cita);
        }
    }

    public void Eliminar(int id)
    {
        lock (_lock) _citas.Remove(BuscarCita(id));
    }

    // ---------- helpers privados ----------

    private Cita BuscarCita(int id) =>
        Guard.Existe(_citas.FirstOrDefault(c => c.Id == id), $"No existe una cita con id {id}.");

    private void ValidarDisponibilidad(int medicoId, DateTime fechaHora, int? ignorarCitaId)
    {
        bool ocupado = _citas.Any(c =>
            c.Id != ignorarCitaId &&
            c.Medico.Id == medicoId &&
            c.Estado != EstadoCita.Cancelada &&
            Math.Abs((c.FechaHora - fechaHora).TotalMinutes) < DuracionCita.TotalMinutes);

        Guard.SinConflicto(!ocupado, $"El médico {medicoId} ya tiene una cita en ese horario.");
    }

    private static CitaResponseDto Mapear(Cita c)
    {
        return new CitaResponseDto
        {
            Id = c.Id,
            PacienteId = c.Paciente.Id,
            Paciente = c.Paciente.Nombre,
            MedicoId = c.Medico.Id,
            Medico = c.Medico.Nombre,
            Especialidad = c.Medico.Especialidad,
            FechaHora = c.FechaHora,
            Motivo = c.Motivo,
            Estado = c.Estado.ToString()
        };
    }
}
