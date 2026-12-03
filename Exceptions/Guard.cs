namespace CitasMedicas.Api.Exceptions;

/// <summary>
/// Único lugar donde se lanzan las excepciones de negocio. Los servicios solo declaran sus reglas
/// y GlobalExceptionHandler convierte la excepción en la respuesta HTTP.
/// </summary>
public static class Guard
{
    /// <summary>Devuelve el recurso o responde 404 si no existe.</summary>
    public static T Existe<T>(T? recurso, string mensaje) where T : class =>
        recurso ?? throw new NotFoundException(mensaje);

    /// <summary>Responde 400 si la regla de negocio no se cumple.</summary>
    public static void ReglaDeNegocio(bool cumple, string mensaje)
    {
        if (!cumple) throw new BusinessRuleException(mensaje);
    }

    /// <summary>Responde 409 si el recurso ya no está disponible (por ejemplo, horario ocupado).</summary>
    public static void SinConflicto(bool disponible, string mensaje)
    {
        if (!disponible) throw new ConflictException(mensaje);
    }
}
