using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using RedeSocialPet.Domain.Repositories;
using System;
using System.Threading.Tasks;
using System.Security.Claims;

namespace RedeSocialPet.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	[Authorize]
	public class PostsController : ControllerBase
	{
		private readonly IMediator _mediator;
		private readonly IReadOnlyPostRepository _readRepo;

		public PostsController(IMediator mediator, IReadOnlyPostRepository readRepo)
		{
			_mediator = mediator;
			_readRepo = readRepo;
		}

		[HttpPost]
		public async Task<IActionResult> Create([FromBody] CreatePostRequest request)
		{
			// Verificar se o pet pertence ao usuário logado
			var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized();

			// Aqui você pode adicionar validação para verificar se o pet pertence ao user

			var cmd = new CreatePostCommand(request.PetId, request.MediaUrl, request.Caption);
			var postId = await _mediator.Send(cmd);
			return CreatedAtAction(nameof(GetById), new { id = postId }, new { id = postId });
		}

		[HttpGet]
		[AllowAnonymous]
		public async Task<IActionResult> GetFeed([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
		{
			var posts = await _readRepo.GetRecentPostsAsync(page, pageSize);
			return Ok(posts);
		}

		[HttpGet("{id}")]
		[AllowAnonymous]
		public async Task<IActionResult> GetById(Guid id)
		{
			var post = await _readRepo.GetByIdAsync(id);
			if (post == null) return NotFound();
			return Ok(post);
		}
	}

	public class CreatePostRequest
	{
		public Guid PetId { get; set; }
		public string MediaUrl { get; set; } = string.Empty;
		public string Caption { get; set; } = string.Empty;
	}
}