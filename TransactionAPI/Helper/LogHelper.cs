using log4net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography;
using System.Text;

namespace TransactionAPI.Helper
{
    public static class LogHelper
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(LogHelper));

        // Log incoming request — mask password
        public static void LogRequest(string endpoint, object request)
        {
            var sanitized = MaskPassword(request);
            Log.Info($"[REQUEST] {endpoint} | {sanitized}");
        }

        // Log outgoing response
        public static void LogResponse(string endpoint, object response)
        {
            var json = JsonConvert.SerializeObject(response);
            Log.Info($"[RESPONSE] {endpoint} | {json}");
        }

        // Log any error
        public static void LogError(string endpoint, string message)
        {
            Log.Error($"[ERROR] {endpoint} | {message}");
        }

        // Find partnerpassword field and replace with SHA-256 hash
        private static string MaskPassword(object obj)
        {
            var json = JsonConvert.SerializeObject(obj);
            var token = JToken.Parse(json);
            MaskToken(token);
            return token.ToString(Formatting.None);
        }

        private static void MaskToken(JToken token)
        {
            if (token is JObject obj)
            {
                foreach (var property in obj.Properties())
                {
                    if (property.Name.ToLower() == "partnerpassword")
                    {
                        // Encrypt using SHA-256 instead of plain text
                        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(property.Value.ToString()));
                        property.Value = Convert.ToHexString(hash).ToLower();
                    }
                    else
                    {
                        MaskToken(property.Value);
                    }
                }
            }
            else if (token is JArray array)
            {
                foreach (var item in array)
                    MaskToken(item);
            }
        }
    }
}
