namespace Domain.Abstractions;


//El dominio está en el centro, no se entera de quien lo usa ni de nada.
//Pero si hay ciertos métodos que el dominio sabe que van a existir
//Sabe que hacen, más no como lo hacen.
public interface IRepository<TEntidad,TId> where TEntidad : class
{ 
    //Regresa Task(Promesas de que va a regresar algo más adelante)
    Task<TEntidad?> GetByIdAsync(TId id);
    Task<IEnumerable<TEntidad>> GetAllAsync();
    Task AddAsync(TEntidad entity);
    Task UpdateAsync(TEntidad entity);
    Task DeleteAsync(TEntidad entity);
    Task<int> SaveChangesAsync();
}