using Application.DTOs.Visits;
using Domain;
using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases.Visits
{
    public class RegisterExitUseCase
    {
        private readonly IRepository<VisitEntity, Guid> _repository;
        private readonly IVisitRepository<VisitEntity> _visitRepository;


        public RegisterExitUseCase(IRepository<VisitEntity, Guid> repository, IVisitRepository<VisitEntity> visitRepository)
        {
            _repository = repository;
            _visitRepository = visitRepository;
        }


        public async Task<VisitEntity> ExecuteAsync(RegisterExitDto dto)
        {
            VisitEntity? visit;

            if (dto.VisitId.HasValue)
            {
                visit = await _repository.GetByIdAsync(dto.VisitId.Value);

                if(visit == null)
                {
                    throw new InvalidOperationException("No se encontró la visita especificada.");
                }
                else if (!string.IsNullOrWhiteSpace(dto.Code))
                {
                    visit = await _visitRepository.GetActiveVisitByPersonCodeAsync(dto.Code);

                    if(visit == null)
                    {
                        throw new InvalidOperationException("No se encontró la visita activa para el código de persona especificado.");
                    }
                }
                else
                {
                    throw new InvalidOperationException("Debe proporcionar un VisitId o un código de persona.");
                }


                visit.RegisterExitTime(dto.ExitTime);
                await _repository.UpdateAsync(visit);
                return visit;
            }
            throw new InvalidOperationException("No se encontró la visita activa para el código de persona especificado.");

        }
    }
}
