using MediatR;

namespace RedeSocialPet.Application.Commands.Pets
{
    public class CreatePetCommand : IRequest<Guid>
    {
        public string Name { get; set; }
        public string Species { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public string Description { get; set; }
        public Guid UserId { get; set; }

        public CreatePetCommand(string name, string species, string breed, int age, string description, Guid userId)
        {
            Name = name;
            Species = species;
            Breed = breed;
            Age = age;
            Description = description;
            UserId = userId;
        }
    }
}