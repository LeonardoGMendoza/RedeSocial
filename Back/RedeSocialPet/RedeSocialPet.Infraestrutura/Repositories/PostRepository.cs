using Microsoft.EntityFrameworkCore;
using RedeSocialPet.Domain.Entities;
using RedeSocialPet.Domain.Repositories;
using RedeSocialPet.Infraestrutura.Data;

namespace RedeSocialPet.Infraestrutura.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _context;

        public PostRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Post post)
        {
            await _context.Posts.AddAsync(post);
        }

        public async Task<Post?> GetByIdAsync(Guid id)
        {
            return await _context.Posts.FirstOrDefaultAsync(p => p.Id == id);
        }
    }
}
