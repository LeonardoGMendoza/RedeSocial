namespace RedeSocialPet.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Guid UserId { get; set; } // Adicione esta propriedade
        public string PasswordHash { get; set; } = null!; // senha hash (não em texto puro)
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relação com Pets
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
