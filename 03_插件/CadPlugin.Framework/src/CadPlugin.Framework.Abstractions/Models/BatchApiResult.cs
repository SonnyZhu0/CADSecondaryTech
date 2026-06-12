using System.Collections.Generic;

namespace CadPlugin.Framework.Abstractions.Models
{
    /// <summary>
    /// 批量操作汇总结果，包含每条记录的单独结果。
    /// </summary>
    public sealed class BatchApiResult
    {
        public bool AllSuccess { get; set; }
        public int TotalCount { get; set; }
        public int SuccessCount { get; set; }
        public int FailCount { get; set; }
        public long TotalElapsedMs { get; set; }
        public List<ApiResult> Results { get; set; } = new List<ApiResult>();
    }
}
