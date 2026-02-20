namespace Kylin.GameSDK.Models
{
    public class ListingsQuery
    {
        public string ItemId { get; set; }
        public string Sort { get; set; } = "price_asc";
        public int Limit { get; set; } = 20;
        public int Offset { get; set; } = 0;
        public long? MinPrice { get; set; }
        public long? MaxPrice { get; set; }
    }
}
