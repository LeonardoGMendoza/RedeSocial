using MediatR;

namespace RedeSocialPet.Application.DTOs.Commands.Post
{
    public record CreatePostCommand(Guid PetId, string MediaUrl, string Caption) : IRequest<Guid>;
}