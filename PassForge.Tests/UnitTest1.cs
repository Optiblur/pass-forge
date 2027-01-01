using System;
using System.Reflection.Emit;
using PassForge;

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
        [Fact]
        public void Generate_DigitsOnly_HasUniformDistribution()
        {
            var generator = new PasswordGenerator();
            generator.IncludeLowercase = false;
            generator.IncludeUppercase = false;
            generator.IncludeDigits = true;
            generator.IncludeSpecialChars = false;
            generator.Length = 64;

            int[] counts = new int[10];
            int totalChars = 0;



            for(int i=0; i< 200; i++)
            {
                string password = generator.Generate();
                foreach(char znak in password)
                {
                    int cyfra = znak - '0';
                    counts[cyfra]++;
                    totalChars++;
                }
            }

            double expected = totalChars / 10.0;
            double chiSquared = 0;

            for (int cyfra = 0; cyfra < 10; cyfra++)
            {
                double roznica = counts[cyfra] - expected;
                chiSquared += (roznica * roznica) / expected;
            }

            Assert.True(chiSquared < 16.919);
        }
    }
}    