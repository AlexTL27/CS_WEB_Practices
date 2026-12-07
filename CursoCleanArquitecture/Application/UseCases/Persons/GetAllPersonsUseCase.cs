using Domain;

namespace Application.UseCases.Persons;

using Domain.Abstractions;
public class GetAllPersonsUseCase
{
    //aquí se trabaja con interfaz
    private readonly IRepository<PersonEntity, Guid> _personRepository;

    public GetAllPersonsUseCase(IRepository<PersonEntity, Guid> personRepository)
    {
        _personRepository = personRepository;
    }

    public async Task<IEnumerable<PersonEntity>> ExecuteAsync()
    {
        return await _personRepository.GetAllAsync();
    }
}