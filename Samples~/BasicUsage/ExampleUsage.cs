using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Kylin.GameSDK;
using Kylin.GameSDK.Models;
using UnityEngine;

/// <summary>
/// Example usage of the Supabase Game SDK.
/// Attach to a GameObject and assign the settings ScriptableObject.
/// </summary>
public class ExampleUsage : MonoBehaviour
{
    [SerializeField] private GameClientSettings settings;

    private GameClient _client;

    private async void Start()
    {
        _client = new GameClient(settings);

        // Try restore existing session
        bool restored = await _client.Auth.RestoreSessionAsync();
        if (restored)
        {
            Debug.Log("Session restored!");
        }
        else
        {
            // Login with email/password
            await _client.Auth.LoginAsync("test@example.com", "password123");
            Debug.Log($"Logged in as {_client.Auth.UserId}");
        }

        // Run examples
        await ProfileExample();
        await CurrencyExample();
        await InventoryExample();
        await GachaExample();
        await GuildExample();
        await RankingExample();
        await MailboxExample();
        await TradingExample();
    }

    private async UniTask ProfileExample()
    {
        // Get profile
        var profile = await _client.Core.GetProfileAsync();
        Debug.Log($"Profile: {profile.DisplayName} (Lv.{profile.Level})");

        // Update profile
        var updated = await _client.Core.UpdateProfileAsync(displayName: "NewName");
        Debug.Log($"Updated name: {updated.DisplayName}");

        // Server time
        var time = await _client.Core.GetServerTimeAsync();
        Debug.Log($"Server time: {time.ServerTimeUtc}");
    }

    private async UniTask CurrencyExample()
    {
        // Get balances
        var balances = await _client.Currency.GetBalanceAsync();
        foreach (var b in balances)
            Debug.Log($"  {b.CurrencyId}: {b.Amount}");

        // Get currency types
        var types = await _client.Currency.GetTypesAsync();
        Debug.Log($"Currency types: {types.Count}");

        // Get transactions
        var txns = await _client.Currency.GetTransactionsAsync(limit: 10);
        Debug.Log($"Recent transactions: {txns.Count}");
    }

    private async UniTask InventoryExample()
    {
        // Get item catalog
        var items = await _client.Inventory.GetItemsAsync();
        Debug.Log($"Item catalog: {items.Count} items");

        // Get my inventory
        var myItems = await _client.Inventory.GetMyInventoryAsync();
        foreach (var item in myItems)
            Debug.Log($"  {item.ItemId} x{item.Quantity} (+{item.EnhanceLevel})");
    }

    private async UniTask GachaExample()
    {
        // Get available pools
        var pools = await _client.Gacha.GetPoolsAsync();
        if (pools.Count == 0) return;

        var poolId = pools[0].Id;
        Debug.Log($"Pool: {pools[0].Name} (Cost: {pools[0].CostAmount})");

        // Check pity
        var pity = await _client.Gacha.GetPityAsync();
        Debug.Log($"Pity counters: {pity.Count}");

        // Single pull with error handling
        try
        {
            var result = await _client.Gacha.PullAsync(poolId);
            Debug.Log($"Pulled: {result.ItemId} ({result.Rarity}) pity={result.IsPityHit}");
        }
        catch (GameException ex) when (ex.Code == ErrorCode.InsufficientFunds)
        {
            Debug.LogWarning("Not enough currency for gacha pull!");
        }

        // Multi pull
        try
        {
            var results = await _client.Gacha.PullMultiAsync(poolId);
            Debug.Log($"Multi pull: {results.Count} items");
        }
        catch (GameException ex)
        {
            Debug.LogWarning($"Multi pull failed: {ex.Code} - {ex.Message}");
        }
    }

    private async UniTask GuildExample()
    {
        // List guilds
        var list = await _client.Guild.ListAsync(page: 1, limit: 10);
        Debug.Log($"Guilds: {list.Guilds.Count} (total: {list.Total})");

        // Check my guild
        var membership = await _client.Guild.GetMyGuildAsync();
        if (membership != null)
        {
            Debug.Log($"My guild: {membership.Guild?.Name} (role: {membership.Role})");
        }
        else
        {
            Debug.Log("Not in a guild");
        }
    }

    private async UniTask RankingExample()
    {
        // Get leaderboards
        var boards = await _client.Ranking.GetLeaderboardsAsync();
        if (boards.Count == 0) return;

        var boardId = boards[0].Id;

        // Get top rankings
        var result = await _client.Ranking.GetRankingsAsync(boardId, limit: 10);
        foreach (var entry in result.Rankings)
            Debug.Log($"  #{entry.Rank} {entry.DisplayName}: {entry.Score}");

        // Get my rank
        var myRank = await _client.Ranking.GetMyRankAsync(boardId);
        Debug.Log($"My rank: #{myRank.Rank} (score: {myRank.Score})");
    }

    private async UniTask MailboxExample()
    {
        // Get unread count
        var unread = await _client.Mailbox.GetUnreadCountAsync();
        Debug.Log($"Unread mail: {unread.Count}");

        // List mail
        var mail = await _client.Mailbox.ListAsync(limit: 10);
        foreach (var m in mail)
            Debug.Log($"  [{m.MailType}] {m.Title} (read: {m.IsRead})");

        // Claim all
        var claimed = await _client.Mailbox.ClaimAllAsync();
        Debug.Log($"Claimed from {claimed.Count} mails");
    }

    private async UniTask TradingExample()
    {
        // Browse listings
        var listings = await _client.Trading.GetListingsAsync(new ListingsQuery
        {
            Sort = "price_asc",
            Limit = 10
        });
        Debug.Log($"Marketplace listings: {listings.Count}");

        // Get my listings
        var myListings = await _client.Trading.GetMyListingsAsync();
        Debug.Log($"My listings: {myListings.Count}");

        // Get trade history
        var history = await _client.Trading.GetHistoryAsync(limit: 10);
        Debug.Log($"Trade history: {history.Count}");
    }
}
