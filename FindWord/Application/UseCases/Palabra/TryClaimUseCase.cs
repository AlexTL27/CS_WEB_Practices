using Application.DTOs.PalabrasDTOs;
using Domain;
using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases.Palabra
{
    public class TryClaimUseCase
    {
        private readonly IPalabraRepository<PalabraEntity> _palabraRepository;


        public TryClaimUseCase(IPalabraRepository<PalabraEntity> palabraRepository)
        {
            _palabraRepository = palabraRepository;
        }


        public async Task<EstadoIntentoPalabra> ExecuteAsync(TryClaimDto dto)
        {
            dto.PalabraRecibida = PalabraEntity.Normalizar(dto.PalabraRecibida);
            
            var estadoPalabra = await _palabraRepository.TryClaimAsync(dto.PalabraRecibida, dto.EncontradaPor);
            
            if(estadoPalabra == EstadoIntentoPalabra.ReclamadaAhora)
            {
                await _palabraRepository.SaveChangesAsync();
            }
            return estadoPalabra;

        }
    }
}
