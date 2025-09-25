using RedeSocialPet.Domain.Entities;

namespace RedeSocialPet.Domain.Repositories
{
    public interface IReadOnlyPostRepository
    {
        Task<IEnumerable<Post>> GetRecentPostsAsync(int page = 1, int pageSize = 20);
        Task<Post?> GetByIdAsync(Guid id);
    }
}