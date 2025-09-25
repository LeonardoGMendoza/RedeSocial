using MediatR;

namespace RedeSocialPet.Application.Commands.Pets
{
    public class UpdatePetCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Species { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public string Description { get; set; }

        public UpdatePetCommand(Guid id, string name, string species, string breed, int age, string description)
        {
            Id = id;
            Name = name;
            Species = species;
            Breed = breed;
            Age = age;
            Description = description;
        }
    }
}