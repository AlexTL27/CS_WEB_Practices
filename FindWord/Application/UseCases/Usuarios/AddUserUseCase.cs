using Domain;
using Domain.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases.Usuarios
{
    public class AddUserUseCase
    {
        private readonly IUsuarioRepository<UsuarioEntity> _usuarioRepository;


        public AddUserUseCase(IUsuarioRepository<UsuarioEntity> usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        //Al entrar el endpoint, se agregara un usuario automaticamente
        public async Task<string?> ExecuteAsync()
        {
            var user = UsuarioEntity.Create();

            _usuarioRepository.Add(user);
            await _usuarioRepository.SaveChangesAsync();
            return user.AccessCode;
        }
    }
}
