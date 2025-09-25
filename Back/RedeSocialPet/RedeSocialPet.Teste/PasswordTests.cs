using Xunit;
using FluentAssertions;

namespace RedeSocialPet.Teste
{
    public class PasswordTests
    {
        [Fact]
        public void BCrypt_DeveHashESenhaCorretamente()
        {
            // Arrange
            var password = "minhaSenhaSegura123";

            // Act
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var isValid = BCrypt.Net.BCrypt.Verify(password, hash);

            // Assert
            hash.Should().NotBe(password);
            isValid.Should().BeTrue();
        }
    }
}