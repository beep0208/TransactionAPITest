using Newtonsoft.Json;

namespace TransactionAPI.Model
{
    public class TransactionRes
    {
        [JsonProperty("result")]
        public int result { get; set; }  

        [JsonProperty("totalamount", NullValueHandling = NullValueHandling.Ignore)]
        public long? totalAmount { get; set; }  

        [JsonProperty("totaldiscount", NullValueHandling = NullValueHandling.Ignore)]
        public long? totalDiscount { get; set; }  

        [JsonProperty("finalamount", NullValueHandling = NullValueHandling.Ignore)]
        public long? finalAmount { get; set; } 

        [JsonProperty("resultmessage", NullValueHandling = NullValueHandling.Ignore)]
        public string? resultMessage { get; set; }  
    }
}
