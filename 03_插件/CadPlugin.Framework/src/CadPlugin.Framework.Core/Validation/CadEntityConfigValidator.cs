using System;
using CadPlugin.Framework.Abstractions.Models;

namespace CadPlugin.Framework.Core.Validation
{
    public static class CadEntityConfigValidator
    {
        public static void Validate(CadEntityConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config), "配置对象不能为空。");
            }

            if (string.IsNullOrWhiteSpace(config.EntityType))
            {
                throw new ArgumentException("EntityType 不能为空。", nameof(config));
            }

            if (config.InsertPoint == null)
            {
                throw new ArgumentException("InsertPoint 不能为空。", nameof(config));
            }

            if (config.Scale == null)
            {
                throw new ArgumentException("Scale 不能为空。", nameof(config));
            }

            if (config.Scale.X <= 0 || config.Scale.Y <= 0 || config.Scale.Z <= 0)
            {
                throw new ArgumentException("Scale.x/y/z 必须大于 0。", nameof(config));
            }

            if (string.Equals(config.EntityType, "BlockReference", StringComparison.OrdinalIgnoreCase) &&
                string.IsNullOrWhiteSpace(config.BlockName))
            {
                throw new ArgumentException("当 EntityType 为 BlockReference 时，BlockName 必填。", nameof(config));
            }
        }
    }
}
