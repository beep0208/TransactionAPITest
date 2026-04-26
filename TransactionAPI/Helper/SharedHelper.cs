using System.Security.Cryptography;
using System.Text;

namespace TransactionAPI.Helpers
{
    public static class SharedHelper
    {
        //Signature
        public static string GenerateSignature(string sigTimestamp, string partnerKey,
            string partnerRefNo, long totalAmount, string partnerPassword)
        {
            var concatenated = sigTimestamp + partnerKey + partnerRefNo + totalAmount.ToString() + partnerPassword;

            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(concatenated));
            var hex = Convert.ToHexString(bytes).ToLower();
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(hex));
        }

        public static bool VerifySignature(string expectedSig, string sigTimestamp, string partnerKey,
            string partnerRefNo, long totalAmount, string partnerPassword)
        {
            var generatedSig = GenerateSignature(sigTimestamp, partnerKey, partnerRefNo, totalAmount, partnerPassword);
            return generatedSig == expectedSig;
        }

        
        //Discounts
        public static (long totalDiscount, long finalAmount) CalculateDiscount(long totalAmount)
        {
            long baseDiscount = GetBaseDiscount(totalAmount);
            long conditionalDiscount = GetConditionalDiscount(totalAmount);

            long totalDiscount = baseDiscount + conditionalDiscount;

            // Total discounts cannot exceed 20% 
            long maxDiscount = (long)(totalAmount * 0.20);
            if (totalDiscount > maxDiscount)
                totalDiscount = maxDiscount;

            long finalAmount = totalAmount - totalDiscount;

            return (totalDiscount, finalAmount);
        }

        private static long GetBaseDiscount(long totalAmount)
        {
            if (totalAmount < 20000)                                
                return 0;
            else if (totalAmount >= 20000 && totalAmount <= 50000)  // MYR 200 - 500
                return (long)(totalAmount * 0.05);
            else if (totalAmount >= 50100 && totalAmount <= 80000)  // MYR 501 - 800
                return (long)(totalAmount * 0.07);
            else if (totalAmount >= 80100 && totalAmount <= 120000) // MYR 801 - 1200
                return (long)(totalAmount * 0.10);
            else                                                    // > MYR 1200
                return (long)(totalAmount * 0.15);
        }

        private static long GetConditionalDiscount(long totalAmount)
        {
            long conditionalDiscount = 0;

            // Prime number and > MYR 500 
            if (totalAmount > 50000 && IsPrime(totalAmount))
                conditionalDiscount += (long)(totalAmount * 0.08);

            // Ends in digit 5 and > MYR 900
            if (totalAmount > 90000 && totalAmount % 10 == 5)
                conditionalDiscount += (long)(totalAmount * 0.10);

            return conditionalDiscount;
        }

        private static bool IsPrime(long number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (long i = 3; i <= Math.Sqrt(number); i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
