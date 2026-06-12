using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.DatabaseServices;

namespace CadPlugin.Framework.AutoCAD.Services
{
    public static class AttributeService
    {
        public static void WriteBlockAttributes(BlockReference blockReference, Transaction transaction, IDictionary<string, string> attributes)
        {
            if (attributes == null || attributes.Count == 0)
            {
                return;
            }

            BlockTableRecord blockDefinition = (BlockTableRecord)transaction.GetObject(blockReference.BlockTableRecord, OpenMode.ForRead);
            foreach (ObjectId objectId in blockDefinition)
            {
                DBObject dbObject = transaction.GetObject(objectId, OpenMode.ForRead);
                if (!(dbObject is AttributeDefinition attributeDefinition) || attributeDefinition.Constant)
                {
                    continue;
                }

                AttributeReference attributeReference = new AttributeReference();
                attributeReference.SetAttributeFromBlock(attributeDefinition, blockReference.BlockTransform);

                string tag = (attributeDefinition.Tag ?? string.Empty).ToUpperInvariant();
                if (attributes.TryGetValue(tag, out string value))
                {
                    attributeReference.TextString = value;
                }
                else if (attributes.TryGetValue(attributeDefinition.Tag ?? string.Empty, out value))
                {
                    attributeReference.TextString = value;
                }

                blockReference.AttributeCollection.AppendAttribute(attributeReference);
                transaction.AddNewlyCreatedDBObject(attributeReference, true);
            }
        }
    }
}
