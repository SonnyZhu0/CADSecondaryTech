using System.Collections.Generic;

namespace CadPlugin.BlockConfigDemo.Models
{
    public sealed class CadPointConfig
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

    public sealed class CadScaleConfig
    {
        public double X { get; set; } = 1.0;
        public double Y { get; set; } = 1.0;
        public double Z { get; set; } = 1.0;
    }

    public sealed class CadStyleConfig
    {
        public short ColorIndex { get; set; } = 256;
        public string Linetype { get; set; } = "ByLayer";
    }

    public sealed class CadEntityConfig
    {
        public string Version { get; set; } = "1.0";
        public string DrawingUnit { get; set; } = "mm";
        public string TargetSpace { get; set; } = "ModelSpace";
        public string EntityType { get; set; } = string.Empty;
        public string Layer { get; set; } = "0";
        public string BlockName { get; set; } = string.Empty;
        public CadPointConfig InsertPoint { get; set; } = new CadPointConfig();
        public CadScaleConfig Scale { get; set; } = new CadScaleConfig();
        public double Rotation { get; set; }
        public Dictionary<string, string> Attributes { get; set; } = new Dictionary<string, string>();
        public CadStyleConfig Style { get; set; } = new CadStyleConfig();
        public Dictionary<string, string> Metadata { get; set; } = new Dictionary<string, string>();
    }

    public sealed class ApiResult
    {
        public bool Success { get; set; }
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public long ElapsedMs { get; set; }
    }
}
