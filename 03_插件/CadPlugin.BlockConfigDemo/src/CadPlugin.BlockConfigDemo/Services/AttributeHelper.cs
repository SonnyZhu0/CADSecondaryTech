using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;

namespace CadPlugin.BlockConfigDemo.Services
{
    public static class AttributeHelper
    {
        public static void WriteBlockAttributes(BlockReference blockRef, Transaction tr, IDictionary<string, string> attributes)
        {
            if (attributes == null || attributes.Count == 0)
            {
                return;
            }

            BlockTableRecord blockDef = (BlockTableRecord)tr.GetObject(blockRef.BlockTableRecord, OpenMode.ForRead);
            foreach (ObjectId id in blockDef)
            {
                DBObject obj = tr.GetObject(id, OpenMode.ForRead);
                if (!(obj is AttributeDefinition attrDef) || attrDef.Constant)
                {
                    continue;
                }

                AttributeReference attrRef = new AttributeReference();
                attrRef.SetAttributeFromBlock(attrDef, blockRef.BlockTransform);

                string tag = (attrDef.Tag ?? string.Empty).ToUpperInvariant();
                if (attributes.TryGetValue(tag, out string value))
                {
                    attrRef.TextString = value;
                }
                else if (attributes.TryGetValue(attrDef.Tag ?? string.Empty, out value))
                {
                    attrRef.TextString = value;
                }

                blockRef.AttributeCollection.AppendAttribute(attrRef);
                tr.AddNewlyCreatedDBObject(attrRef, true);
            }
        }
    }
}
