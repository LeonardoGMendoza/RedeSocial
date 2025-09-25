namespace RedeSocialPet.Domain.Entities
{
    public class Post
    {
        public Guid Id { get; set; }
        public Guid PetId { get; set; }
        public string MediaUrl { get; set; } = null!; // Adicione esta propriedade
        public string Caption { get; set; } = null!; // Adicione esta propriedade
        public DateTime CreatedAt { get; set; }

        // Navegações
        public Pet Pet { get; set; } = null!;
        public Analysis Analysis { get; set; } = null!;
    }
}