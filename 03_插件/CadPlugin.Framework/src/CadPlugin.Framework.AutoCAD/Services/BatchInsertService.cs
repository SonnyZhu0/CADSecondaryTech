using System;
using System.Collections.Generic;
using System.Diagnostics;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CadPlugin.Framework.Abstractions.Models;
using CadPlugin.Framework.Core.Diagnostics;
using CadPlugin.Framework.Core.Validation;

namespace CadPlugin.Framework.AutoCAD.Services
{
    /// <summary>
    /// 批量插块服务：
    /// - 按 BatchPageSize 分批提交事务，避免超大批量时事务过长。
    /// - 每批内任意单条失败不影响其他批次。
    /// - 返回 BatchApiResult，包含每条记录的执行结果。
    /// </summary>
    public sealed class BatchInsertService
    {
        private readonly IPluginLogger _logger;
        private readonly int _pageSize;

        public BatchInsertService(IPluginLogger logger, int pageSize = 50)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _pageSize = pageSize > 0 ? pageSize : 50;
        }

        public BatchApiResult BatchInsert(BatchEntityConfig batch)
        {
            if (batch == null) throw new ArgumentNullException(nameof(batch));

            Stopwatch total = Stopwatch.StartNew();
            BatchApiResult batchResult = new BatchApiResult
            {
                TotalCount = batch.Items?.Count ?? 0
            };

            if (batch.Items == null || batch.Items.Count == 0)
            {
                batchResult.AllSuccess = true;
                return batchResult;
            }

            _logger.Info($"批量插入开始: {batch.BatchName}，共 {batch.TotalCount} 条");

            // 应用全局默认值
            ApplyDefaults(batch);

            Document document = Application.DocumentManager.MdiActiveDocument;
            Database database = document.Database;

            // 分页处理
            int total2 = batch.Items.Count;
            for (int offset = 0; offset < total2; offset += _pageSize)
            {
                int count = Math.Min(_pageSize, total2 - offset);
                List<CadEntityConfig> page = batch.Items.GetRange(offset, count);

                using (DocumentLock docLock = document.LockDocument())
                using (Transaction tr = database.TransactionManager.StartTransaction())
                {
                    BlockTable blockTable = (BlockTable)tr.GetObject(database.BlockTableId, OpenMode.ForRead);

                    foreach (CadEntityConfig item in page)
                    {
                        ApiResult itemResult = InsertOne(item, database, tr, blockTable);
                        batchResult.Results.Add(itemResult);

                        if (itemResult.Success) batchResult.SuccessCount++;
                        else batchResult.FailCount++;
                    }

                    tr.Commit();
                }
            }

            batchResult.AllSuccess = batchResult.FailCount == 0;
            batchResult.TotalElapsedMs = total.ElapsedMilliseconds;
            _logger.Info($"批量插入完成: 成功 {batchResult.SuccessCount}，失败 {batchResult.FailCount}，耗时 {batchResult.TotalElapsedMs}ms");
            return batchResult;
        }

        private ApiResult InsertOne(
            CadEntityConfig config,
            Database database,
            Transaction tr,
            BlockTable blockTable)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                CadEntityConfigValidator.Validate(config);

                LayerService.EnsureLayerExists(database, tr, config.Layer);

                if (!blockTable.Has(config.BlockName))
                {
                    return ApiResult.Fail(ErrorCodes.BlockMissing,
                        "块定义不存在: " + config.BlockName, sw.ElapsedMilliseconds);
                }

                string targetSpaceName = string.Equals(config.TargetSpace, "PaperSpace",
                    StringComparison.OrdinalIgnoreCase)
                    ? BlockTableRecord.PaperSpace
                    : BlockTableRecord.ModelSpace;

                BlockTableRecord space = (BlockTableRecord)tr.GetObject(
                    blockTable[targetSpaceName], OpenMode.ForWrite);

                Point3d pt = new Point3d(config.InsertPoint.X, config.InsertPoint.Y, config.InsertPoint.Z);

                BlockReference br = new BlockReference(pt, blockTable[config.BlockName])
                {
                    Layer = config.Layer,
                    Rotation = config.Rotation,
                    ScaleFactors = new Scale3d(config.Scale.X, config.Scale.Y, config.Scale.Z)
                };

                space.AppendEntity(br);
                tr.AddNewlyCreatedDBObject(br, true);
                AttributeService.WriteBlockAttributes(br, tr, config.Attributes);

                return ApiResult.Ok("插入成功: " + config.BlockName,
                    br.ObjectId.ToString(), sw.ElapsedMilliseconds);
            }
            catch (ArgumentNullException ex)
            {
                _logger.Warn(ex.Message);
                return ApiResult.Fail(ErrorCodes.NullConfig, ex.Message, sw.ElapsedMilliseconds);
            }
            catch (ArgumentException ex)
            {
                _logger.Warn(ex.Message);
                return ApiResult.Fail(ErrorCodes.InvalidConfig, ex.Message, sw.ElapsedMilliseconds);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message);
                return ApiResult.Fail(ErrorCodes.Unknown, ex.Message, sw.ElapsedMilliseconds);
            }
        }

        /// <summary>将 batch 级别默认值填充到每个 item（仅当 item 未明确指定时）。</summary>
        private static void ApplyDefaults(BatchEntityConfig batch)
        {
            foreach (CadEntityConfig item in batch.Items)
            {
                if (string.IsNullOrWhiteSpace(item.Layer))
                {
                    item.Layer = batch.DefaultLayer;
                }

                if (item.Scale == null ||
                    (item.Scale.X == 1.0 && item.Scale.Y == 1.0 && item.Scale.Z == 1.0
                     && batch.DefaultScale != null))
                {
                    // 仅在 item 使用了默认缩放时才用批次全局默认值覆盖
                    item.Scale = batch.DefaultScale ?? item.Scale;
                }
            }
        }
    }
}
