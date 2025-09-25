using Microsoft.EntityFrameworkCore;
using RedeSocialPet.Domain.Entities;
using RedeSocialPet.Domain.Repositories;
using RedeSocialPet.Infraestrutura.Data;

namespace RedeSocialPet.Infraestrutura.Repositories
{
    public class PetRepository : IPetRepository
    {
        private readonly AppDbContext _context;

        public PetRepository(AppDbContext context)
        {
            _context = context;
        }

        // ADICIONE ESTES MÉTODOS QUE ESTÃO FALTANDO:
        public async Task<IEnumerable<Pet>> GetAllAsync()
        {
            return await _context.Pets.ToListAsync();
        }

        public async Task<IEnumerable<Pet>> GetPetsByUserIdAsync(Guid userId)
        {
            return await _context.Pets
                .Where(p => p.UserId == userId)
                .ToListAsync();
        }

        // Métodos existentes:
        public async Task<Pet> GetByIdAsync(Guid id)
        {
            return await _context.Pets.FindAsync(id);
        }

        public async Task AddAsync(Pet pet)
        {
            await _context.Pets.AddAsync(pet);
        }

        public Task UpdateAsync(Pet pet)
        {
            _context.Pets.Update(pet);
            return Task.CompletedTask;
        }

        public async Task DeleteAsync(Guid id)
        {
            var pet = await GetByIdAsync(id);
            if (pet != null)
            {
                _context.Pets.Remove(pet);
            }
        }
    }
}