using Application.DTOs.PalabrasDTOs;
using Application.UseCases.Palabra;
using Domain;
using System.Runtime.CompilerServices;

namespace WebApi.Endpoints
{
    public static class PalabraEndpoints
    {
        public static void MapPalabraEndpoints(this IEndpointRouteBuilder app)
        {
            //donde inicia el api
            var group = app.MapGroup("/api/palabras")
                .WithTags("Palabras");


            //Metodo POST para reclamar palabra
            group.MapPost("/", async (TryClaimUseCase useCase, TryClaimDto dto) =>
            {
                if (string.IsNullOrWhiteSpace(dto.PalabraRecibida))
                    return Results.BadRequest(new { error = "La palabra es obligatoria." });
                try
                {
                    EstadoIntentoPalabra estado = await useCase.ExecuteAsync(dto);
                    return estado switch
                    {
                        EstadoIntentoPalabra.ReclamadaAhora => Results.Ok(new { estado = "reclamada_con_exito" }),
                        EstadoIntentoPalabra.NoExiste => Results.NotFound(new { estado = "no_existe" }),
                        EstadoIntentoPalabra.NoDisponible => Results.Conflict(new { estado = "no_disponible" }),
                        _ => Results.StatusCode(StatusCodes.Status500InternalServerError)
                    };
                }
                catch(Exception ex) 
                {
                    return Results.BadRequest($"Un error ha sucedidó {ex.Message}");
                }
            });
        }
    }
}
