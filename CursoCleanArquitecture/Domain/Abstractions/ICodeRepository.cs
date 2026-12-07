namespace Domain.Abstractions;

public interface ICodeRepository<TEntidad> where TEntidad : class
{
    //Metodo que regresa una entidad o nada, recibe un code
    Task<TEntidad?> GetByCodeAsync(string code);
    
    Task<bool> ExistWithCodeAsync(string code);
    
}