using System.Security.Cryptography;
using System.Text;

namespace MerchantApi.Utils
{
    public static class SignatureUtil
    {
        public static string ComputeSignature(string timestamp, string merchantCode, string merchantName, string orderRefNo, long totalAmount, string merchantPasswordEncoded)
        {
            var concat = $"{timestamp}{merchantCode}{merchantName}{orderRefNo}{totalAmount}{merchantPasswordEncoded}";
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(concat)));
        }
    }
}
