using System.IO;
using System.Text.Json;
using CadPlugin.BlockConfigDemo.Models;

namespace CadPlugin.BlockConfigDemo.Services
{
    public static class JsonConfigLoader
    {
        private static readonly JsonSerializerOptions SerializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        };

        public static CadEntityConfig Load(string path)
        {
            string json = File.ReadAllText(path);
            CadEntityConfig config = JsonSerializer.Deserialize<CadEntityConfig>(json, SerializerOptions);
            return config ?? new CadEntityConfig();
        }
    }
}
