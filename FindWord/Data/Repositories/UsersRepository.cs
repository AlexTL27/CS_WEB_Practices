using Data.Persistance;
using Domain;
using Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Repositories
{
    public class UsersRepository : IUsuarioRepository<UsuarioEntity>
    {
        private readonly ApplicationDbContext _context;

        public UsersRepository(ApplicationDbContext context)
        {
            _context = context;
        }


        public UsuarioEntity Add(UsuarioEntity entity)
        {
            _context.Usuarios.Add(entity);
            return entity;

        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

    }
}
