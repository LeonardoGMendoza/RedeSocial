using System;

namespace RedeSocialPet.API.Controllers
{
    public class CreatePostRequest
    {
        public Guid PetId { get; set; }
        public string MediaUrl { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
    }
}