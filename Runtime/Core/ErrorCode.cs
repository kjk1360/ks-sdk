namespace Kylin.GameSDK
{
    public static class ErrorCode
    {
        // Auth
        public const string Unauthorized = "UNAUTHORIZED";
        public const string Forbidden = "FORBIDDEN";

        // Validation
        public const string InvalidInput = "INVALID_INPUT";
        public const string MissingField = "MISSING_FIELD";

        // Resources
        public const string NotFound = "NOT_FOUND";
        public const string AlreadyExists = "ALREADY_EXISTS";
        public const string Conflict = "CONFLICT";

        // Currency
        public const string InsufficientFunds = "INSUFFICIENT_FUNDS";
        public const string CurrencyNotFound = "CURRENCY_NOT_FOUND";
        public const string MaxAmountExceeded = "MAX_AMOUNT_EXCEEDED";

        // Inventory
        public const string ItemNotFound = "ITEM_NOT_FOUND";
        public const string InsufficientItems = "INSUFFICIENT_ITEMS";
        public const string InventoryFull = "INVENTORY_FULL";

        // Gacha
        public const string PoolNotFound = "POOL_NOT_FOUND";
        public const string PoolInactive = "POOL_INACTIVE";

        // Guild
        public const string GuildFull = "GUILD_FULL";
        public const string GuildNotFound = "GUILD_NOT_FOUND";
        public const string AlreadyInGuild = "ALREADY_IN_GUILD";
        public const string LevelTooLow = "LEVEL_TOO_LOW";
        public const string NotGuildLeader = "NOT_GUILD_LEADER";

        // Trading
        public const string ListingNotFound = "LISTING_NOT_FOUND";
        public const string ListingExpired = "LISTING_EXPIRED";
        public const string CannotBuyOwn = "CANNOT_BUY_OWN";

        // Mailbox
        public const string MailNotFound = "MAIL_NOT_FOUND";
        public const string MailAlreadyClaimed = "MAIL_ALREADY_CLAIMED";
        public const string MailExpired = "MAIL_EXPIRED";

        // General
        public const string InternalError = "INTERNAL_ERROR";
        public const string RateLimited = "RATE_LIMITED";
    }
}
