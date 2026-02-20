using System;

namespace Kylin.GameSDK
{
    public class GameException : Exception
    {
        public string Code { get; }
        public int HttpStatus { get; }

        public GameException(string code, string message, int httpStatus = 0)
            : base(message)
        {
            Code = code;
            HttpStatus = httpStatus;
        }

        public override string ToString()
        {
            return $"[GameException] {Code}: {Message} (HTTP {HttpStatus})";
        }
    }
}
