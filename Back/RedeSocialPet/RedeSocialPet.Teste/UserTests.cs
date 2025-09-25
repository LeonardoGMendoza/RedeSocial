using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RedeSocialPet.Application.DTOs.Commands.Users;
using RedeSocialPet.Application.Handlers.Users;
using RedeSocialPet.Infraestrutura.Data;
using Xunit;

namespace RedeSocialPet.Teste
{
    public class UserTests
    {
        [Fact]
        public async Task CreateUserCommandHandler_DeveCriarUsuarioComSucesso()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "Test_CreateUser")
                .Options;

            using var context = new AppDbContext(options);
            var handler = new CreateUserCommandHandler(context);

            var command = new CreateUserCommand(
                "João Silva",
                "joao@email.com",
                "senha123"
            );

            // Act
            var userId = await handler.Handle(command, CancellationToken.None);

            // Assert
            userId.Should().NotBe(Guid.Empty);

            var user = await context.Users.FindAsync(userId);
            user.Should().NotBeNull();
            user.Name.Should().Be("João Silva");
            user.Email.Should().Be("joao@email.com");
        }
    }
}