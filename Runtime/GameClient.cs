using Kylin.GameSDK.Modules;

namespace Kylin.GameSDK
{
    public class GameClient
    {
        public AuthManager Auth { get; }
        public CoreModule Core { get; }
        public CurrencyModule Currency { get; }
        public InventoryModule Inventory { get; }
        public GachaModule Gacha { get; }
        public GuildModule Guild { get; }
        public RankingModule Ranking { get; }
        public MailboxModule Mailbox { get; }
        public TradingModule Trading { get; }

        private readonly ApiClient _apiClient;
        private readonly TokenStorage _tokenStorage;

        public GameClient(GameClientSettings settings)
        {
            _tokenStorage = new TokenStorage();
            _apiClient = new ApiClient(settings, _tokenStorage);

            Auth = new AuthManager(settings, _tokenStorage);
            Core = new CoreModule(_apiClient);
            Currency = new CurrencyModule(_apiClient);
            Inventory = new InventoryModule(_apiClient);
            Gacha = new GachaModule(_apiClient);
            Guild = new GuildModule(_apiClient);
            Ranking = new RankingModule(_apiClient);
            Mailbox = new MailboxModule(_apiClient);
            Trading = new TradingModule(_apiClient);
        }
    }
}
