using Data.Persistence;
using Domain;
using Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.Repositories
{
    public class PersonRepository : IRepository<PersonEntity, Guid>, ICodeRepository<PersonEntity>
    {
        private readonly ApplicationDbContext _context;

        public PersonRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PersonEntity?> GetByIdAsync(Guid id)
        {
            return await _context.Persons
                .FirstOrDefaultAsync(p => p.Id == id);

        }

        public async Task<IEnumerable<PersonEntity>> GetAllAsync() 
        {
            //Si la información es de solo lectura, par hacerla más rápido se puede usar AsNoTracking 
            return await _context.Persons
                .AsNoTracking() //Si despues se modifica la propiedad y se guarda en entity framework con SaveChanges, no funcionará porque el objeto no se vigila
                .OrderBy(p => p.FirstName)
                .ThenBy(p => p.LastName) //Seguido de orderBy sirve para dar otra orden de ordenamiento
                .ToListAsync();
        }

        public async Task AddAsync(PersonEntity entity)
        {
            if (entity == null) 
            { 
                throw new ArgumentNullException(nameof(entity));
            }
            await _context.Persons.AddAsync(entity);
        }

        public Task UpdateAsync(PersonEntity entity)
        {
            if(entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }

            _context.Persons.Update(entity);
            return Task.CompletedTask;
        }




        public Task DeleteAsync(PersonEntity entity)
        {
            if(entity == null)
            {
                throw new ArgumentNullException(nameof(entity));

            }
            _context.Persons.Remove(entity);

            return Task.CompletedTask;
        }

        public async Task<int> SaveChangesAsync()
        {
            return  await _context.SaveChangesAsync();
        }

        //ICodeRepository

        public async Task<PersonEntity?> GetByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code)){
                throw new ArgumentException("El Código no puede estar vacío", nameof(code));
            }

            var normalizedCode = code.ToUpperInvariant();

            return await _context.Persons.FirstOrDefaultAsync(p => p.Code == normalizedCode);
        }


        public async Task<bool> ExistWithCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                throw new ArgumentException("El Código no puede estar vacío", nameof(code));
            }
            var normalizedCode = code.ToUpperInvariant();
            return await _context.Persons.AnyAsync(p => p.Code == normalizedCode);
        }


    }
}
