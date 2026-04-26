using Newtonsoft.Json;



namespace TransactionAPI.Model
{
    public class TransactionReq
    {
        [JsonProperty("partnerkey")]
        public string partnerKey { get; set; } = string.Empty;

        [JsonProperty("partnerrefno")]
        public string partnerRefNo { get; set; } = string.Empty;

        [JsonProperty("partnerpassword")]
        public string partnerPassword { get; set; } = string.Empty; 

        [JsonProperty("totalamount")]
        public long totalAmount { get; set; } 

        [JsonProperty("items")]
        public List<ItemDetail>? items { get; set; }  

        [JsonProperty("timestamp")]
        public string timestamp { get; set; } = string.Empty; 

        [JsonProperty("sig")]
        public string sig { get; set; } = string.Empty;  
    }

    public class ItemDetail
    {
        [JsonProperty("partneritemref")]
        public string partnerItemRef { get; set; } = string.Empty; 

        [JsonProperty("name")]
        public string name { get; set; } = string.Empty; 

        [JsonProperty("qty")]
        public int qty { get; set; }  

        [JsonProperty("unitprice")]
        public long unitPrice { get; set; } 
    }

   

}
