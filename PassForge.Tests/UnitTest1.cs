using PassForge;
using System.Reflection.Emit;

namespace PassForge.Tests
{
    public class PasswordGeneratorTests
    {
        [Fact]
        public void Length_AboveMax_ThrowsException()
        {
            var generator = new PasswordGenerator();
            Assert.Throws<ArgumentOutOfRangeException>(() => generator.Length = 100);
        }
    }
}    