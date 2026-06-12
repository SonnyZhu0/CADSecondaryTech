using System;
using CadPlugin.BlockConfigDemo.Models;

namespace CadPlugin.BlockConfigDemo.Services
{
    public static class ConfigValidator
    {
        public static void Validate(CadEntityConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config), "配置对象不能为空");
            }

            if (string.IsNullOrWhiteSpace(config.EntityType))
            {
                throw new ArgumentException("EntityType 不能为空");
            }

            if (config.InsertPoint == null)
            {
                throw new ArgumentException("InsertPoint 不能为空");
            }

            if (config.Scale == null)
            {
                throw new ArgumentException("Scale 不能为空");
            }

            if (config.Scale.X <= 0 || config.Scale.Y <= 0 || config.Scale.Z <= 0)
            {
                throw new ArgumentException("Scale 必须大于 0");
            }

            if (string.Equals(config.EntityType, "BlockReference", StringComparison.OrdinalIgnoreCase) &&
                string.IsNullOrWhiteSpace(config.BlockName))
            {
                throw new ArgumentException("当 EntityType 为 BlockReference 时，BlockName 必填");
            }
        }
    }
}
