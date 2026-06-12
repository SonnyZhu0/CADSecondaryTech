using System;
using System.Diagnostics;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CadPlugin.Framework.Abstractions.Models;
using CadPlugin.Framework.Core.Diagnostics;
using CadPlugin.Framework.Core.Validation;

namespace CadPlugin.Framework.AutoCAD.Services
{
    public sealed class BlockConfigInsertService
    {
        private readonly IPluginLogger _logger;

        public BlockConfigInsertService(IPluginLogger logger)
        {
            _logger = logger;
        }

        public ApiResult CreateBlockByConfig(CadEntityConfig config)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                CadEntityConfigValidator.Validate(config);

                Document document = Application.DocumentManager.MdiActiveDocument;
                Database database = document.Database;

                using (DocumentLock documentLock = document.LockDocument())
                using (Transaction transaction = database.TransactionManager.StartTransaction())
                {
                    LayerService.EnsureLayerExists(database, transaction, config.Layer);

                    BlockTable blockTable = (BlockTable)transaction.GetObject(database.BlockTableId, OpenMode.ForRead);
                    if (!blockTable.Has(config.BlockName))
                    {
                        return ApiResult.Fail(ErrorCodes.BlockMissing, "块定义不存在: " + config.BlockName, stopwatch.ElapsedMilliseconds);
                    }

                    string targetSpaceName = string.Equals(config.TargetSpace, "PaperSpace", StringComparison.OrdinalIgnoreCase)
                        ? BlockTableRecord.PaperSpace
                        : BlockTableRecord.ModelSpace;

                    BlockTableRecord targetSpace = (BlockTableRecord)transaction.GetObject(
                        blockTable[targetSpaceName],
                        OpenMode.ForWrite);

                    Point3d insertPoint = new Point3d(
                        config.InsertPoint.X,
                        config.InsertPoint.Y,
                        config.InsertPoint.Z);

                    BlockReference blockReference = new BlockReference(insertPoint, blockTable[config.BlockName])
                    {
                        Layer = config.Layer,
                        Rotation = config.Rotation,
                        ScaleFactors = new Scale3d(config.Scale.X, config.Scale.Y, config.Scale.Z)
                    };

                    targetSpace.AppendEntity(blockReference);
                    transaction.AddNewlyCreatedDBObject(blockReference, true);

                    AttributeService.WriteBlockAttributes(blockReference, transaction, config.Attributes);
                    transaction.Commit();

                    _logger.Info("块插入成功: " + config.BlockName);
                    return ApiResult.Ok("块插入成功", blockReference.ObjectId.ToString(), stopwatch.ElapsedMilliseconds);
                }
            }
            catch (ArgumentNullException ex)
            {
                _logger.Error(ex.Message);
                return ApiResult.Fail(ErrorCodes.NullConfig, ex.Message, stopwatch.ElapsedMilliseconds);
            }
            catch (ArgumentException ex)
            {
                _logger.Error(ex.Message);
                return ApiResult.Fail(ErrorCodes.InvalidConfig, ex.Message, stopwatch.ElapsedMilliseconds);
            }
            catch (System.Exception ex)
            {
                _logger.Error(ex.Message);
                return ApiResult.Fail(ErrorCodes.Unknown, ex.Message, stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
