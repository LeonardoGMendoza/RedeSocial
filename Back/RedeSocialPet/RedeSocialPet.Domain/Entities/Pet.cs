namespace RedeSocialPet.Domain.Entities
{
    public class Pet
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public string Species { get; set; } = null!;
        public string Breed { get; set; } = string.Empty;
        public int Age { get; set; } // Adicione esta propriedade
        public string Description { get; set; } = string.Empty; // Adicione esta propriedade
        public DateTime BirthDate { get; set; }
        public Guid UserId { get; set; }

        // Navegações
        public User User { get; set; } = null!;
        public ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}