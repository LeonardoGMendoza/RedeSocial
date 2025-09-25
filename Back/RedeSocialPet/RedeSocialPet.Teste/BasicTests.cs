using Xunit;

namespace RedeSocialPet.Teste
{
    public class BasicTests
    {
        [Fact]
        public void DeveSomarDoisNumerosCorretamente()
        {
            // Arrange
            var a = 5;
            var b = 3;

            // Act
            var resultado = a + b;

            // Assert
            Assert.Equal(8, resultado);
        }

        [Theory]
        [InlineData(1, 1, 2)]
        [InlineData(2, 3, 5)]
        [InlineData(10, 15, 25)]
        public void DeveSomarVariosNumerosCorretamente(int a, int b, int expected)
        {
            // Act
            var resultado = a + b;

            // Assert
            Assert.Equal(expected, resultado);
        }
    }
}