using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Abstractions
{
    public interface IUsuarioRepository <TEntity> where TEntity : class 
    {
        Task<TEntity> AddAsync(TEntity entidad);

        Task<int> SaveChangesAsync();
    }
}
