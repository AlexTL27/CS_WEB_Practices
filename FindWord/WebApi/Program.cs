
using Application.UseCases.Palabra;
using Application.UseCases.Usuarios;
using Data;
using WebApi.Endpoints;


namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddAuthorization();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();


            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Hace falta la Conexión a la DB");


            builder.Services.AddScoped<TryClaimUseCase>();
            builder.Services.AddScoped<AddUserUseCase>();
            builder.Services.AddData(connectionString);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            //Aquí van mis endpoints
            app.MapPalabraEndpoints();
            app.MapUsersEndpoints();

            app.Run();
        }
    }
}
