namespace MerchantApi.Models
{
    public class ItemDetail
    {
        public string ItemRef { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int Quantity { get; set; }
        public long UnitPrice { get; set; }
    }
}
