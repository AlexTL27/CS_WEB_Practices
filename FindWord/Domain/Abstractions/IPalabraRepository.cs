using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Abstractions
{
    public interface IPalabraRepository<TEntity> where TEntity : class
    {
        //Metodo para adivinar palabra, saber si existe, o si esta usada por un jugador
        Task<EstadoIntentoPalabra> TryClaimAsync(string palabra, int usuarioId);
        Task<int> SaveChangesAsync();
    }
}
