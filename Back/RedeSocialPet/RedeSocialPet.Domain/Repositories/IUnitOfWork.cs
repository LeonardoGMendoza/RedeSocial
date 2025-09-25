namespace RedeSocialPet.Domain.Repositories
{
    public interface IUnitOfWork
    {
        IPostRepository PostRepository { get; }
        IPetRepository PetRepository { get; }
        Task<int> SaveChangesAsync();
    }
}
