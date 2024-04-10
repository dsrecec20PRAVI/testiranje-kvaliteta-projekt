using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Services {
    /// <summary>
    /// Provides methods for handling security-related operations.
    /// </summary>
    /// <remarks>
    /// Author: mcrnolatec
    /// </remarks>
    public class SecurityService {
        /// <summary>
        /// Hashes a password using the SHA-256 algorithm.
        /// </summary>
        /// <param name="password">The plain-text password to be hashed.</param>
        /// <returns>The hashed password as a string.</returns>
        public static string HashPassword(string password) {
            using (var sha256 = SHA256.Create()) {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
            }
        }
    }
}
