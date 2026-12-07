using Domain;
using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases.Persons
{
    public class GetPersonByCodeUseCase
    {
        private readonly ICodeRepository<PersonEntity> _codeRepository;



        public GetPersonByCodeUseCase(ICodeRepository<PersonEntity> repository)
        {
            _codeRepository = repository;
        }

        public async Task<PersonEntity> ExecuteAsync(string code)
        {
            var person = await _codeRepository.GetByCodeAsync(code);

            if (person == null) {
                throw new InvalidOperationException($"No se encontró una persona con el código {code}"); 
            }

            return person;

        }
    }
}
