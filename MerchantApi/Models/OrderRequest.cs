using System.Collections.Generic;

namespace MerchantApi.Models
{
    public class OrderRequest
    {
        public string MerchantCode { get; set; } = null!;
        public string MerchantName { get; set; } = null!;
        public string MerchantPassword { get; set; } = null!;
        public string OrderRefNo { get; set; } = null!;
        public long TotalAmount { get; set; }
        public List<ItemDetail>? Items { get; set; }
        public string Timestamp { get; set; } = null!;
        public string Signature { get; set; } = null!;
    }
}
