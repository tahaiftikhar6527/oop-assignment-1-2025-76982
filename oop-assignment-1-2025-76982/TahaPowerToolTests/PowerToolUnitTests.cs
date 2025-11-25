using Xunit;
using TahaPowerToolApp.Models;

namespace PowerToolTests
{
    public class PowerToolUnitTests
    {
        [Fact]
        public void Rent_ShouldMarkUnitAsRented()
        {
            // Arrange
            var tool = new PowerTool("Hilti", "HX300", "Hammer Drill", "HLT-12345", 34.50, false);

            // Act
            tool.Rent();

            // Assert
            Assert.True(tool.IsRented());
        }
    }
}
