using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Generators
{
    public class PasswordGenerator
    {
        public static string Generate()
        {
            Random random = new Random();
            int length = 8;

            string password = AddCharacters(length, random);
            return password;
        }

        private static string AddCharacters(int length, Random random)
        {
            string validChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
            string numbers = "1234567890";
            char[] password = new char[length];

            for (int i = 0; i < length-1; i++)
            {
                password[i] = validChars[random.Next(validChars.Length)];
            }
            password[length-1] = numbers[random.Next(numbers.Length)];

            return new string(password);
        }
    }
}
