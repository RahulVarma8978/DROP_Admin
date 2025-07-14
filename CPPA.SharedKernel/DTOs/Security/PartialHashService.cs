using System.Security.Cryptography;
using System.Text;

namespace CPPA.SharedKernel.Security
{
    public static class PartialHashService
    {
        /// <summary>
        /// Hashes the middle portion of the data while keeping the first and last characters intact.
        /// </summary>
        public static string ComputePartialHash(string data)
        {
            if (string.IsNullOrWhiteSpace(data) || data.Length < 3)
                return data; // Not enough characters to hash, return as is.

            if (data.Contains("@"))
            {
                return HashEmail(data);
            }
            else
            {
                return HashGeneric(data);
            }
        }

        private static string HashGeneric(string data)
        {
            string firstChar = data[0].ToString();
            string lastChar = data[^1].ToString();
            string middlePart = data.Substring(1, data.Length - 2); // Extract middle

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(middlePart));
                string hashedMiddle = Convert.ToBase64String(hashBytes);
                return $"{firstChar}{hashedMiddle}{lastChar}";
            }
        }

        private static string HashEmail(string email)
        {
            var atIndex = email.IndexOf('@');
            var dotIndex = email.LastIndexOf('.');

            string localPart = email.Substring(0, atIndex);
            string domainPart = email.Substring(atIndex + 1, dotIndex - atIndex - 1);
            string tldPart = email.Substring(dotIndex + 1);

            string hashedLocalPart = HashPart(localPart);
            string hashedDomainPart = HashPart(domainPart);
            string hashedTldPart = HashPart(tldPart);

            return $"{hashedLocalPart}@{hashedDomainPart}.{hashedTldPart}";
        }

        private static string HashPart(string part)
        {
            if (part.Length < 3)
                return part; // Not enough characters to hash, return as is.

            string firstChar = part[0].ToString();
            string lastChar = part[^1].ToString();
            string middlePart = part.Substring(1, part.Length - 2); // Extract middle

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(middlePart));
                string hashedMiddle = Convert.ToBase64String(hashBytes);
                return $"{firstChar}{hashedMiddle}{lastChar}";
            }
        }

        /// <summary>
        /// Verifies if the given data matches the stored partially hashed value.
        /// </summary>
        public static bool VerifyPartialHash(string originalData, string hashedValue)
        {
            string expectedHash = ComputePartialHash(originalData);
            return expectedHash == hashedValue;
        }
    }
}