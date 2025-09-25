using RedeSocialPet.Domain.Repositories;
using RedeSocialPet.Infraestrutura.Data;

namespace RedeSocialPet.Infraestrutura.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context,
                         IPostRepository postRepository,
                         IPetRepository petRepository)
        {
            _context = context;
            PostRepository = postRepository;
            PetRepository = petRepository;
        }

        public IPostRepository PostRepository { get; }
        public IPetRepository PetRepository { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}