using Data.Persistance;
using Domain;
using Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Repositories
{
    public class PalabraRepository : IPalabraRepository<PalabraEntity>
    {
        private readonly ApplicationDbContext _context;

        public PalabraRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<EstadoIntentoPalabra> TryClaimAsync(string palabra, int userId)
        {

            PalabraEntity? encontrada = await _context.Palabra.FirstOrDefaultAsync(p => p.Valor == palabra);


            if (encontrada is null)
            {
                // No existe esa palabra en la base de datos
                return EstadoIntentoPalabra.NoExiste;
            }
            if (encontrada.RegistrarEncontrada(userId))
            {
                return EstadoIntentoPalabra.ReclamadaAhora;
            }
            return EstadoIntentoPalabra.NoDisponible;
   
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }


    }
}
