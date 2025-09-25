using RedeSocialPet.Domain.Entities;

namespace RedeSocialPet.Domain.Repositories
{
    public interface IPostRepository
    {
        Task AddAsync(Post post);
        Task<Post?> GetByIdAsync(Guid id);
    }
}
