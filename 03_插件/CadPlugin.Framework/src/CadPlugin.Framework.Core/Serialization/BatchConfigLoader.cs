using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using CadPlugin.Framework.Abstractions.Models;
using CadPlugin.Framework.Core.Diagnostics;

namespace CadPlugin.Framework.Core.Serialization
{
    public sealed class BatchConfigLoader
    {
        private readonly JsonSerializerOptions _serializerOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
            WriteIndented = true
        };

        /// <summary>从 JSON 文件加载批量配置。</summary>
        public BatchEntityConfig Load(string filePath)
        {
            string json = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
            BatchEntityConfig config = JsonSerializer.Deserialize<BatchEntityConfig>(json, _serializerOptions);
            return config ?? new BatchEntityConfig();
        }

        /// <summary>
        /// 从 CSV 文件构造批量配置。
        /// CSV 格式（含表头行）：
        /// blockName,layer,x,y,z,rotation,scaleX,scaleY,scaleZ,attrs...
        /// attrs 列格式：TAG=P-101;DN=100
        /// </summary>
        public BatchEntityConfig LoadFromCsv(string filePath, string defaultLayer = "0")
        {
            string[] lines = File.ReadAllLines(filePath, System.Text.Encoding.UTF8);
            BatchEntityConfig batch = new BatchEntityConfig
            {
                BatchName = Path.GetFileNameWithoutExtension(filePath),
                DefaultLayer = defaultLayer
            };

            for (int i = 1; i < lines.Length; i++)   // 跳过表头
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("#"))
                {
                    continue;
                }

                CadEntityConfig item = ParseCsvLine(line, defaultLayer);
                if (item != null)
                {
                    batch.Items.Add(item);
                }
            }

            return batch;
        }

        private static CadEntityConfig ParseCsvLine(string line, string defaultLayer)
        {
            try
            {
                string[] cols = line.Split(',');
                if (cols.Length < 4)
                {
                    return null;
                }

                var config = new CadEntityConfig
                {
                    EntityType = "BlockReference",
                    BlockName  = cols[0].Trim(),
                    Layer      = cols.Length > 1 && !string.IsNullOrWhiteSpace(cols[1]) ? cols[1].Trim() : defaultLayer,
                    InsertPoint = new CadPointConfig
                    {
                        X = double.TryParse(cols.Length > 2 ? cols[2] : "0", out double x) ? x : 0,
                        Y = double.TryParse(cols.Length > 3 ? cols[3] : "0", out double y) ? y : 0,
                        Z = double.TryParse(cols.Length > 4 ? cols[4] : "0", out double z) ? z : 0,
                    },
                    Rotation = double.TryParse(cols.Length > 5 ? cols[5] : "0", out double rot) ? rot : 0,
                    Scale = new CadScaleConfig
                    {
                        X = double.TryParse(cols.Length > 6 ? cols[6] : "1", out double sx) ? Math.Max(sx, 1e-9) : 1,
                        Y = double.TryParse(cols.Length > 7 ? cols[7] : "1", out double sy) ? Math.Max(sy, 1e-9) : 1,
                        Z = double.TryParse(cols.Length > 8 ? cols[8] : "1", out double sz) ? Math.Max(sz, 1e-9) : 1,
                    }
                };

                // 解析属性列：TAG=P-101;DN=100
                if (cols.Length > 9 && !string.IsNullOrWhiteSpace(cols[9]))
                {
                    foreach (string pair in cols[9].Trim().Split(';'))
                    {
                        int eq = pair.IndexOf('=');
                        if (eq > 0)
                        {
                            config.Attributes[pair.Substring(0, eq).Trim().ToUpperInvariant()] =
                                pair.Substring(eq + 1).Trim();
                        }
                    }
                }

                return config;
            }
            catch
            {
                return null;
            }
        }
    }
}
