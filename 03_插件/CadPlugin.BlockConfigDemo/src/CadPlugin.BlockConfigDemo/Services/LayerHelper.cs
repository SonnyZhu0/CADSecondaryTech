using Autodesk.AutoCAD.Colors;
using Autodesk.AutoCAD.DatabaseServices;

namespace CadPlugin.BlockConfigDemo.Services
{
    public static class LayerHelper
    {
        public static void EnsureLayerExists(Database db, Transaction tr, string layerName)
        {
            LayerTable layerTable = (LayerTable)tr.GetObject(db.LayerTableId, OpenMode.ForRead);
            if (layerTable.Has(layerName))
            {
                return;
            }

            layerTable.UpgradeOpen();
            LayerTableRecord layer = new LayerTableRecord
            {
                Name = layerName,
                Color = Color.FromColorIndex(ColorMethod.ByAci, 7)
            };

            layerTable.Add(layer);
            tr.AddNewlyCreatedDBObject(layer, true);
        }
    }
}
