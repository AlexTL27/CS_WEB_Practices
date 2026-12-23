using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Abstractions
{
    public interface IUsuarioRepository <TEntity> where TEntity : class 
    {
        TEntity Add(TEntity entidad);

        Task<int> SaveChangesAsync();
    }
}
