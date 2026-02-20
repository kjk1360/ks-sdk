using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK.Models;

namespace Kylin.GameSDK.Modules
{
    public class CurrencyModule
    {
        private const string Module = "currency";
        private readonly ApiClient _api;

        public CurrencyModule(ApiClient api) => _api = api;

        /// <summary>Get all currency balances for the current player.</summary>
        public UniTask<List<PlayerCurrency>> GetBalanceAsync()
        {
            return _api.GetAsync<List<PlayerCurrency>>(Module, "/balance");
        }

        /// <summary>Get all currency type definitions.</summary>
        public UniTask<List<CurrencyType>> GetTypesAsync()
        {
            return _api.GetAsync<List<CurrencyType>>(Module, "/types");
        }

        /// <summary>Get currency transaction history.</summary>
        public UniTask<List<CurrencyTransaction>> GetTransactionsAsync(
            int limit = 50, int offset = 0, string currencyId = null)
        {
            var query = new Dictionary<string, string>
            {
                ["limit"] = limit.ToString(),
                ["offset"] = offset.ToString()
            };
            if (!string.IsNullOrEmpty(currencyId))
                query["currency_id"] = currencyId;

            return _api.GetAsync<List<CurrencyTransaction>>(Module, "/transactions", query);
        }
    }
}
