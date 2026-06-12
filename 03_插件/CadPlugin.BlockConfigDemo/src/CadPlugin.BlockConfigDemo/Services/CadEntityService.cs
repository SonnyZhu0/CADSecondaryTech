using System;
using System.Diagnostics;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CadPlugin.BlockConfigDemo.Models;

namespace CadPlugin.BlockConfigDemo.Services
{
    public static class CadEntityService
    {
        public static ApiResult CreateBlockByConfig(CadEntityConfig config)
        {
            Stopwatch sw = Stopwatch.StartNew();

            try
            {
                ConfigValidator.Validate(config);

                Document doc = Application.DocumentManager.MdiActiveDocument;
                Database db = doc.Database;

                using (DocumentLock docLock = doc.LockDocument())
                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    LayerHelper.EnsureLayerExists(db, tr, config.Layer);

                    BlockTable bt = (BlockTable)tr.GetObject(db.BlockTableId, OpenMode.ForRead);
                    if (!bt.Has(config.BlockName))
                    {
                        return new ApiResult
                        {
                            Success = false,
                            Code = 1004,
                            Message = "块定义不存在: " + config.BlockName,
                            ElapsedMs = sw.ElapsedMilliseconds
                        };
                    }

                    string targetSpaceName = string.Equals(config.TargetSpace, "PaperSpace", StringComparison.OrdinalIgnoreCase)
                        ? BlockTableRecord.PaperSpace
                        : BlockTableRecord.ModelSpace;

                    ObjectId spaceId = bt[targetSpaceName];
                    BlockTableRecord space = (BlockTableRecord)tr.GetObject(spaceId, OpenMode.ForWrite);

                    Point3d insertPoint = new Point3d(
                        config.InsertPoint.X,
                        config.InsertPoint.Y,
                        config.InsertPoint.Z);

                    BlockReference br = new BlockReference(insertPoint, bt[config.BlockName])
                    {
                        Layer = config.Layer,
                        Rotation = config.Rotation,
                        ScaleFactors = new Scale3d(config.Scale.X, config.Scale.Y, config.Scale.Z)
                    };

                    space.AppendEntity(br);
                    tr.AddNewlyCreatedDBObject(br, true);
                    AttributeHelper.WriteBlockAttributes(br, tr, config.Attributes);
                    tr.Commit();

                    return new ApiResult
                    {
                        Success = true,
                        Code = 0,
                        Message = "块插入成功",
                        EntityId = br.ObjectId.ToString(),
                        ElapsedMs = sw.ElapsedMilliseconds
                    };
                }
            }
            catch (ArgumentNullException ex)
            {
                return new ApiResult
                {
                    Success = false,
                    Code = 1001,
                    Message = ex.Message,
                    ElapsedMs = sw.ElapsedMilliseconds
                };
            }
            catch (ArgumentException ex)
            {
                return new ApiResult
                {
                    Success = false,
                    Code = 1002,
                    Message = ex.Message,
                    ElapsedMs = sw.ElapsedMilliseconds
                };
            }
            catch (Exception ex)
            {
                return new ApiResult
                {
                    Success = false,
                    Code = 9999,
                    Message = ex.Message,
                    ElapsedMs = sw.ElapsedMilliseconds
                };
            }
        }
    }
}
