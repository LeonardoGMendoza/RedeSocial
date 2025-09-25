using MediatR;
using RedeSocialPet.Application.DTOs.Commands.Post;
using RedeSocialPet.Domain.Entities;
using RedeSocialPet.Domain.Repositories;

namespace RedeSocialPet.Application.Handlers.Posts
{
    public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreatePostCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        {
            var post = new Post
            {
                Id = Guid.NewGuid(),
                PetId = request.PetId,
                MediaUrl = request.MediaUrl,
                Caption = request.Caption,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.PostRepository.AddAsync(post);
            await _unitOfWork.SaveChangesAsync();
            return post.Id;
        }
    }
}