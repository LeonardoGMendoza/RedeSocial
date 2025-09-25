using MediatR;

namespace RedeSocialPet.Application.Commands.Pets
{
    public class DeletePetCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public DeletePetCommand(Guid id)
        {
            Id = id;
        }
    }
}