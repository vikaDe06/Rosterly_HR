using System;
using System.Security.Cryptography;

namespace Rosterly_HR.Security
{
    // Turns a password into a hash. 
    // Stored format: iterations.salt.hash
    public static class PasswordHasher
    {
        private const int Iterations = 100000;   // more iterations make guessing slower
        private const int SaltSize = 16;         // random bytes added to each password
        private const int HashSize = 32;         // length of the hash in bytes

        public static string Hash(string password)
        {
            // Make a random salt, so two users with the same password get different hashes.
            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(HashSize);
            }

            return Iterations + "." + Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string stored)
        {
            
            string[] parts = stored.Split('.');
            if (parts.Length != 3)
            {
                return false;
            }

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] savedHash = Convert.FromBase64String(parts[2]);

            // Hash the typed password with the same salt, then compare the two hashes.
            byte[] typedHash;

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, iterations, HashAlgorithmName.SHA256))
            {
                typedHash = pbkdf2.GetBytes(savedHash.Length);
            }
            return SameBytes(typedHash, savedHash);
        }

        private static bool SameBytes(byte[] first, byte[] second)
        {
            if (first.Length != second.Length)
            {
                return false;
            }

            int difference = 0;
            for (int i = 0; i < first.Length; i++)
            {
                difference = difference | (first[i] ^ second[i]);   
            }
            return difference == 0;
        }
    }
}