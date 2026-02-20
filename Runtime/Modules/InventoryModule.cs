using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;

namespace Kylin.GameSDK.Modules
{
    public class InventoryModule
    {
        private const string Module = "inventory";
        private readonly ApiClient _api;

        public InventoryModule(ApiClient api) => _api = api;

        /// <summary>Get all item definitions (catalog).</summary>
        public UniTask<List<ItemDefinition>> GetItemsAsync()
        {
            return _api.GetAsync<List<ItemDefinition>>(Module, "/items");
        }

        /// <summary>Get the current player's inventory.</summary>
        public UniTask<List<PlayerInventoryItem>> GetMyInventoryAsync()
        {
            return _api.GetAsync<List<PlayerInventoryItem>>(Module, "/my");
        }

        /// <summary>Sell an item from inventory.</summary>
        public UniTask<SellResult> SellAsync(string inventoryId, int quantity)
        {
            var body = new SellRequest
            {
                InventoryId = inventoryId,
                Quantity = quantity
            };
            return _api.PostAsync<SellResult>(Module, "/sell", body);
        }

        /// <summary>Enhance an item (blocking, server-side RNG).</summary>
        public UniTask<PlayerInventoryItem> EnhanceAsync(
            string inventoryId, string costCurrency, long costAmount)
        {
            var body = new EnhanceRequest
            {
                InventoryId = inventoryId,
                CostCurrency = costCurrency,
                CostAmount = costAmount
            };
            return _api.PostAsync<PlayerInventoryItem>(Module, "/enhance", body);
        }
    }
}
