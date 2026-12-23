using Data.Persistance;
using Data.Repositories;
using Domain;
using Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Data
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddData(this IServiceCollection services,string connectionString)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(connectionString));


            services.AddScoped<IPalabraRepository<PalabraEntity>, PalabraRepository>();
            services.AddScoped<IUsuarioRepository<UsuarioEntity>, UsersRepository>();


            return services;
        }
    }
}
