using RedeSocialPet.Domain.Entities;

namespace RedeSocialPet.Domain.Repositories
{
    public interface IPetRepository
    {
        // ADICIONE ESTES MÉTODOS NA INTERFACE:
        Task<IEnumerable<Pet>> GetAllAsync();
        Task<IEnumerable<Pet>> GetPetsByUserIdAsync(Guid userId);

        // Métodos existentes:
        Task<Pet> GetByIdAsync(Guid id);
        Task AddAsync(Pet pet);
        Task UpdateAsync(Pet pet);
        Task DeleteAsync(Guid id);
    }
}