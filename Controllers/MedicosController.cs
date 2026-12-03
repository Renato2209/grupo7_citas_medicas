using CitasMedicas.Api.DTOs;
using CitasMedicas.Api.Models;
using CitasMedicas.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CitasMedicas.Api.Controllers;

/// <summary>Consulta de médicos (datos de prueba) y de su agenda de citas.</summary>
[ApiController]
[Route("api/[controller]")]
public class MedicosController : ControllerBase
{
    private readonly IMedicoService _medicos;
    private readonly ICitaService _citas;

    public MedicosController(IMedicoService medicos, ICitaService citas)
    {
        _medicos = medicos;
        _citas = citas;
    }

    /// <summary>Lista los médicos disponibles.</summary>
    /// <response code="200">Lista de médicos.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Medico>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Medico>> Listar() => Ok(_medicos.ObtenerTodos());

    /// <summary>Obtiene un médico por su id.</summary>
    /// <response code="200">Médico encontrado.</response>
    /// <response code="404">El médico no existe.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Medico), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<Medico> ObtenerPorId(int id) => Ok(_medicos.ObtenerPorId(id));

    /// <summary>Lista las citas de un médico (ordenadas por fecha).</summary>
    /// <response code="200">Agenda del médico (puede estar vacía).</response>
    /// <response code="404">El médico no existe.</response>
    [HttpGet("{id:int}/citas")]
    [ProducesResponseType(typeof(IEnumerable<CitaResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<CitaResponseDto>> ObtenerCitas(int id) => Ok(_citas.ObtenerPorMedico(id));
}
