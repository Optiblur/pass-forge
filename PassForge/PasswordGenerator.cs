using System;
using System.Text;
using System.Security.Cryptography;

namespace PassForge
{
    internal class PasswordGenerator
    {
        private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string DigitChars = "0123456789";
        private const string SpecialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        private int _length;

        public int Length
        {
            get => _length;
            set
            {
                if (value < 4) _length = 4;
                else _length = value;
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

        public string Generate()
        {
            StringBuilder allowedChars = new StringBuilder();

            if (IncludeLowercase) allowedChars.Append(LowercaseChars);
            if (IncludeUppercase) allowedChars.Append(UppercaseChars);
            if (IncludeDigits) allowedChars.Append(DigitChars);
            if (IncludeSpecialChars) allowedChars.Append(SpecialChars);

            if (allowedChars.Length == 0)
            {
                allowedChars.Append(LowercaseChars);
            }

            StringBuilder result = new StringBuilder();

            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] buffer = new byte[4];

                for (int i = 0; i < Length; i++)
                {
                    rng.GetBytes(buffer);
                    uint randomNumber = BitConverter.ToUInt32(buffer, 0);

                    int index = (int)(randomNumber % (uint)allowedChars.Length);

                    result.Append(allowedChars[index]);
                }
            }

            return result.ToString();
        }
    }
}