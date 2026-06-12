using System.IO;
using System.Text.Json;
using CadPlugin.Framework.Abstractions.Models;

namespace CadPlugin.Framework.Core.Serialization
{
    public sealed class JsonConfigLoader
    {
        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = true
        };

        public CadEntityConfig Load(string filePath)
        {
            string json = File.ReadAllText(filePath);
            CadEntityConfig? config = JsonSerializer.Deserialize<CadEntityConfig>(json, _serializerOptions);
            return config ?? new CadEntityConfig();
        }
    }
}
