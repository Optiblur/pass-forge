using System;
using System.Security.Cryptography;
using System.Text;

namespace PassForge
{
    public class PasswordGenerator
    {
        private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string DigitChars = "0123456789";
        private const string SpecialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        private int _length;
        private const int MinLength = 4;
        private const int MaxLength = 64;

        public int Length
        {
            get => _length;
            set
            {
                if (value < MinLength || value > MaxLength)
                    throw new ArgumentOutOfRangeException(
                        nameof(value), $"Length must be between {MinLength} and {MaxLength}.");
                _length = value;
            }
        }

        public bool IncludeLowercase { get; set; }
        public bool IncludeUppercase { get; set; }
        public bool IncludeDigits { get; set; }
        public bool IncludeSpecialChars { get; set; }

        public PasswordGenerator()
        {
            Length = 12;
            IncludeLowercase = true;
            IncludeUppercase = true;
            IncludeDigits = true;
            IncludeSpecialChars = false;
        }

        private string BuildAllowedChars()
        {
            StringBuilder allowedChars = new StringBuilder();

            if (IncludeLowercase) allowedChars.Append(LowercaseChars);
            if (IncludeUppercase) allowedChars.Append(UppercaseChars);
            if (IncludeDigits) allowedChars.Append(DigitChars);
            if (IncludeSpecialChars) allowedChars.Append(SpecialChars);

            if (allowedChars.Length == 0)
            {
                throw new InvalidOperationException("At least one character type must be selected.");
            }

            return allowedChars.ToString();
        }

        public string Generate()
        {
            string allowedChars = BuildAllowedChars();
            StringBuilder result = new StringBuilder();

            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] buffer = new byte[4];
                uint zone = (uint.MaxValue / (uint)allowedChars.Length) * (uint)allowedChars.Length;

                for (int i = 0; i < Length; i++)
                {
                    uint randomNumber;
                    do
                    {
                        rng.GetBytes(buffer);
                        randomNumber = BitConverter.ToUInt32(buffer, 0);
                    } while (randomNumber >= zone);

                    int index = (int)(randomNumber % (uint)allowedChars.Length);
                    result.Append(allowedChars[index]);
                }
            }

            return result.ToString();
        }

        public double CalculateEntropy()
        {
            string allowedChars = BuildAllowedChars();
            return Length * Math.Log(allowedChars.Length, 2);
        }
    }
}
