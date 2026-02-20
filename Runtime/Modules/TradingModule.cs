using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;

namespace Kylin.GameSDK.Modules
{
    public class TradingModule
    {
        private const string Module = "trading";
        private readonly ApiClient _api;

        public TradingModule(ApiClient api) => _api = api;

        /// <summary>Browse active marketplace listings.</summary>
        public UniTask<List<MarketplaceListing>> GetListingsAsync(ListingsQuery query = null)
        {
            query ??= new ListingsQuery();
            var q = new Dictionary<string, string>
            {
                ["sort"] = query.Sort,
                ["limit"] = query.Limit.ToString(),
                ["offset"] = query.Offset.ToString()
            };
            if (!string.IsNullOrEmpty(query.ItemId))
                q["item_id"] = query.ItemId;
            if (query.MinPrice.HasValue)
                q["min_price"] = query.MinPrice.Value.ToString();
            if (query.MaxPrice.HasValue)
                q["max_price"] = query.MaxPrice.Value.ToString();

            return _api.GetAsync<List<MarketplaceListing>>(Module, "/listings", q);
        }

        /// <summary>Get the current player's own listings.</summary>
        public UniTask<List<MarketplaceListing>> GetMyListingsAsync()
        {
            return _api.GetAsync<List<MarketplaceListing>>(Module, "/my-listings");
        }

        /// <summary>Get trade history.</summary>
        public UniTask<List<TradeHistory>> GetHistoryAsync(int limit = 20, int offset = 0)
        {
            var query = new Dictionary<string, string>
            {
                ["limit"] = limit.ToString(),
                ["offset"] = offset.ToString()
            };
            return _api.GetAsync<List<TradeHistory>>(Module, "/history", query);
        }

        /// <summary>Create a new marketplace listing.</summary>
        public UniTask<MarketplaceListing> CreateListingAsync(
            string inventoryId, int quantity, string priceCurrency,
            long priceAmount, int? expiresInHours = null)
        {
            var body = new CreateListingRequest
            {
                InventoryId = inventoryId,
                Quantity = quantity,
                PriceCurrency = priceCurrency,
                PriceAmount = priceAmount,
                ExpiresInHours = expiresInHours
            };
            return _api.PostAsync<MarketplaceListing>(Module, "/create", body);
        }

        /// <summary>Buy a marketplace listing.</summary>
        public UniTask<BuyResult> BuyAsync(string listingId)
        {
            return _api.PostAsync<BuyResult>(Module, "/buy", new { listing_id = listingId });
        }

        /// <summary>Cancel own listing.</summary>
        public UniTask<MarketplaceListing> CancelAsync(string listingId)
        {
            return _api.PostAsync<MarketplaceListing>(Module, "/cancel",
                new { listing_id = listingId });
        }
    }
}
