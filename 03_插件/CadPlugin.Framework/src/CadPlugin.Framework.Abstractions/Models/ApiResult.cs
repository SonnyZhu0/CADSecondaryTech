namespace CadPlugin.Framework.Abstractions.Models
{
    public sealed class ApiResult
    {
        public bool Success { get; set; }
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public long ElapsedMs { get; set; }

        public static ApiResult Ok(string message, string entityId, long elapsedMs)
        {
            return new ApiResult
            {
                Success = true,
                Code = 0,
                Message = message,
                EntityId = entityId,
                ElapsedMs = elapsedMs
            };
        }

        public static ApiResult Fail(int code, string message, long elapsedMs)
        {
            return new ApiResult
            {
                Success = false,
                Code = code,
                Message = message,
                ElapsedMs = elapsedMs
            };
        }
    }
}
