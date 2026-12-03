namespace CitasMedicas.Api.Models;

/// <summary>Entidad que representa una cita. No contiene lógica de negocio: esa vive en CitaService.</summary>
public class Cita
{
    public int Id { get; }
    public Paciente Paciente { get; }
    public Medico Medico { get; set; }
    public DateTime FechaHora { get; set; }
    public string Motivo { get; set; }
    public EstadoCita Estado { get; set; }

    public Cita(int id, Paciente paciente, Medico medico, DateTime fechaHora, string motivo)
    {
        Id = id;
        Paciente = paciente;
        Medico = medico;
        FechaHora = fechaHora;
        Motivo = motivo;
        Estado = EstadoCita.Pendiente;
    }
}
