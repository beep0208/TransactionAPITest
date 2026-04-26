using System.Text;
using TransactionAPI.Helper;
using TransactionAPI.Helpers;
using TransactionAPI.Model;

namespace TransactionAPI.Services
{
    public class TransactionService : ITransactionService
    {
        private static readonly List<Partner> AllowedPartners = new()
        {
            new Partner { partnerKey = "FG-00001", partnerName = "FAKEGOOGLE", partnerPassword = "FAKEPASSWORD1234" },
            new Partner { partnerKey = "FG-00002", partnerName = "FAKEPEOPLE", partnerPassword = "FAKEPASSWORD4578" }
        };

        public TransactionRes ProcessTransaction(TransactionReq request)
        {
           //validate all fields 

            if (request == null)
                return Fail("Request body is required.");

            // partnerkey: mandatory and max 50
            if (string.IsNullOrEmpty(request.partnerKey))
                return Fail("partnerkey is required.");
            if (request.partnerKey.Length > 50)
                return Fail("partnerkey must not exceed 50 characters.");

            // partnerrefno: mandatory and max 50
            if (string.IsNullOrEmpty(request.partnerRefNo))
                return Fail("partnerrefno is required.");
            if (request.partnerRefNo.Length > 50)
                return Fail("partnerrefno must not exceed 50 characters.");

            // partnerpassword: mandatory and max 50
            if (string.IsNullOrEmpty(request.partnerPassword))
                return Fail("partnerpassword is required.");
            if (request.partnerPassword.Length > 50)
                return Fail("partnerpassword must not exceed 50 characters.");

            // totalamount: mandatory and positive value
            if (request.totalAmount == 0)
                return Fail("totalamount is required.");
            if (request.totalAmount < 0)
                return Fail("totalamount must be a positive value.");

            // timestamp: mandatory and valid ISO 8601
            if (string.IsNullOrEmpty(request.timestamp))
                return Fail("timestamp is required.");
            if (!DateTime.TryParse(request.timestamp, null,
                    System.Globalization.DateTimeStyles.RoundtripKind, out var parsedTime))
                return Fail("timestamp must be a valid ISO 8601 format e.g. 2024-08-15T02:11:22.0000000Z.");

            // timestamp expiry: must be within +-5 minutes of server time
            var serverTime = DateTime.UtcNow;
            var timeDifference = Math.Abs((serverTime - parsedTime.ToUniversalTime()).TotalMinutes);
            if (timeDifference > 5)
                return Fail("Expired.");

            // sig: mandatory
            if (string.IsNullOrEmpty(request.sig))
                return Fail("sig is required.");

            // items: optional, validate got the each item if provided
            if (request.items != null)
            {
                foreach (var item in request.items)
                {
                    if (string.IsNullOrEmpty(item.partnerItemRef))
                        return Fail("partneritemref is required.");
                    if (item.partnerItemRef.Length > 50)
                        return Fail("partneritemref must not exceed 50 characters.");

                    if (string.IsNullOrEmpty(item.name))
                        return Fail("name is required.");
                    if (item.name.Length > 100)
                        return Fail("name must not exceed 100 characters.");

                    if (item.qty == 0)
                        return Fail("qty is required.");
                    if (item.qty < 0)
                        return Fail("qty must be a positive value.");
                    if (item.qty > 5)
                        return Fail("qty must not exceed 5.");

                    if (item.unitPrice == 0)
                        return Fail("unitprice is required.");
                    if (item.unitPrice < 0)
                        return Fail("unitprice must be a positive value.");
                }

                var itemsTotal = request.items.Sum(i => i.qty * i.unitPrice);
                if (itemsTotal != request.totalAmount)
                    return Fail("Invalid Total Amount.");
            }

            // validate allowed partners
            

            string decodedPassword;
            try
            {
                var passwordBytes = Convert.FromBase64String(request.partnerPassword);
                decodedPassword = Encoding.UTF8.GetString(passwordBytes);
            }
            catch(Exception ex)
            {
                LogHelper.LogError("/api/submittrxmessage"," Exception occured during decoding password : " + ex.Message);

                return Fail("Access Denied!");
            }

            var partner = AllowedPartners.FirstOrDefault(p =>
                p.partnerName == request.partnerKey &&
                p.partnerKey == request.partnerRefNo &&
                p.partnerPassword == decodedPassword);

            if (partner == null)
            {
                LogHelper.LogError("/api/submittrxmessage", "Access Denied! Invalid partner credentials.");
                return Fail("Access Denied!");
            }

            //Validate signature
            var sigTimestamp = parsedTime.ToString("yyyyMMddHHmmss");

            if (!SharedHelper.VerifySignature(request.sig, sigTimestamp, request.partnerKey,
                    request.partnerRefNo, request.totalAmount, request.partnerPassword))
            {
                LogHelper.LogError("/api/submittrxmessage", "Access Denied! Signature Mismatch.");
                return Fail("Access Denied!");
            }


            //calculate result
            var (totalDiscount, finalAmount) = SharedHelper.CalculateDiscount(request.totalAmount);


            return new TransactionRes
            {
                result = 1,
                totalAmount = request.totalAmount,
                totalDiscount = totalDiscount,
                finalAmount = finalAmount
            };
        }

        private static TransactionRes Fail(string message)
        {
            return new TransactionRes { result = 0, resultMessage = message };
        }
    }
}
