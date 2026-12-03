using System.Reflection;
using System.Text.Json.Serialization;
using CitasMedicas.Api.Exceptions;
using CitasMedicas.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Rutas en minúsculas (/api/citas) y estados del enum aceptados como número o como texto
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Documentación de endpoints a partir de los comentarios XML (///)
    var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    options.IncludeXmlComments(xml);
});

// Singleton: los datos en memoria deben vivir mientras corre la aplicación
builder.Services.AddSingleton<IMedicoService, MedicoService>();
builder.Services.AddSingleton<IPacienteService, PacienteService>();
builder.Services.AddSingleton<ICitaService, CitaService>();

// Manejo de excepciones centralizado
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

// La raíz (http://localhost:5080) redirige a la documentación interactiva
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
