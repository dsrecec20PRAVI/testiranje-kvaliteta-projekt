using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PresentationLayerWPF.Verifiers
{
    /// Author: mcrnolatec
    public class RegistrationVerifier
    {
        public static bool IsValidName(string input)
        {            
            return !string.IsNullOrWhiteSpace(input) && input.Length <= 50 && input.All(char.IsLetter);
        }
        public static bool IsValidEmail(string email)
        {
            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return System.Text.RegularExpressions.Regex.IsMatch(email, emailPattern);
        }
        public static bool IsValidPassword(string password)
        {
            return !string.IsNullOrWhiteSpace(password)
                && password.Length >= 8 
                && password.Any(char.IsLetter) 
                && password.Any(char.IsDigit); 
        }
    }
}
