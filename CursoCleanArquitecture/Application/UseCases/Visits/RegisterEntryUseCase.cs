using Application.DTOs.Visits;
using Domain;
using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases.Visits
{
    public class RegisterEntryUseCase
    {
        public readonly IRepository<VisitEntity, Guid> _repository;
        public readonly IVisitRepository<VisitEntity> _visitRepository;
        public readonly ICodeRepository<PersonEntity> _personRepository;


        public RegisterEntryUseCase(IRepository<VisitEntity, Guid> repository, IVisitRepository<VisitEntity> visitRepository, ICodeRepository<PersonEntity> personRepository)
        {
            _repository = repository;
            _visitRepository = visitRepository;
            _personRepository = personRepository;   
        }


        public async Task<VisitEntity> ExecuteAsync(RegisterEntryDto dto)
        {
            Guid personId;

            if (dto.PersonGuid.HasValue)
            {
                personId = dto.PersonGuid.Value;
            }
            else if (!string.IsNullOrEmpty(dto.code))
            {
                var person = await _personRepository.GetByCodeAsync(dto.code);
                if(person == null)
                {
                    throw new InvalidOperationException("No se encontró una persona con el código proporcionado.");
                }
                personId = person.Id;
            }
            else
            {
                throw new InvalidOperationException("Debe proporcionar un PersonGuid o un código de persona.");
            }

            if(await _visitRepository.HasActiveVisitAsync(personId))
            {
                throw new InvalidOperationException("Esta persona ya tiene una visita activa.");
            }

            var visit = new VisitEntity(personId, dto.EntryTime);
            await _repository.AddAsync(visit);
            await _repository.SaveChangesAsync();

            return await _repository.GetByIdAsync(visit.Id) ?? throw new InvalidOperationException("No se pudo obtener la visita registrada.");


        }
    }
}
