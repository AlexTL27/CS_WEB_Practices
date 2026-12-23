using Application.UseCases.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Endpoints
{
    public static class UsuariosEndpoind
    {
        public static void MapUsersEndpoints(this IEndpointRouteBuilder app)
        {
            // Donde inicia el grupo de endpoints
            var group = app.MapGroup("/api/users")
                .WithTags("Users");

            group.MapPost("/", async (AddUserUseCase useCase) =>
            {
                try
                {
                    var user = await useCase.ExecuteAsync();
                    return Results.Created($"/api/users/{user}", user);
                }
                catch (DbUpdateException)
                {
                    return Results.Conflict(new { error = "No se pudo crear el usuario por un conflicto de datos." });
                }
                catch (Exception ex)
                {
                    return Results.InternalServerError(ex.Message);
                }
            });
        }
    }
}
