using System.Security.Cryptography;
using System.Text;

namespace CPPA.DROP.Consumer.UI.Services
{
    public interface IEmailEncryptionService
    {
        string EncryptEmail(string email);
        string DecryptEmail(string encryptedEmail);
    }

    public class EmailEncryptionService : IEmailEncryptionService
    {
        private readonly string _encryptionKey;
        private readonly ILogger<EmailEncryptionService> _logger;

        public EmailEncryptionService(IConfiguration configuration, ILogger<EmailEncryptionService> logger)
        {
            _logger = logger;
            _encryptionKey = configuration["ConsumerEmailEncryptionKey"]; // 32 chars for AES-256

            // Ensure key is exactly 32 characters for AES-256
            if (_encryptionKey.Length != 32)
            {
                _encryptionKey = _encryptionKey.PadRight(32, '0').Substring(0, 32);
            }
        }

        public string EncryptEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return string.Empty;

            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(_encryptionKey);
                    aes.GenerateIV();

                    using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                    using (var msEncrypt = new MemoryStream())
                    {
                        // Prepend IV to the encrypted data
                        msEncrypt.Write(aes.IV, 0, aes.IV.Length);

                        using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            swEncrypt.Write(email);
                        }

                        return Convert.ToBase64String(msEncrypt.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error encrypting email");
                throw new InvalidOperationException("Failed to encrypt email", ex);
            }
        }

        public string DecryptEmail(string encryptedEmail)
        {
            if (string.IsNullOrEmpty(encryptedEmail))
                return string.Empty;

            try
            {
                var fullCipher = Convert.FromBase64String(encryptedEmail);

                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(_encryptionKey);

                    // Extract IV from the beginning of the cipher text
                    var iv = new byte[aes.BlockSize / 8];
                    var cipher = new byte[fullCipher.Length - iv.Length];

                    Array.Copy(fullCipher, 0, iv, 0, iv.Length);
                    Array.Copy(fullCipher, iv.Length, cipher, 0, cipher.Length);

                    aes.IV = iv;

                    using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                    using (var msDecrypt = new MemoryStream(cipher))
                    using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    using (var srDecrypt = new StreamReader(csDecrypt))
                    {
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrypting email");
                throw new InvalidOperationException("Failed to decrypt email", ex);
            }
        }
    }
}