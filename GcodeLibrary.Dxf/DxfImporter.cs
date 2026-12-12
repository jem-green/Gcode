using DXFLibrary;
using GcodeLibrary;
using ShapeLibrary;

namespace GcodeLibrary.Dxf
{
    public sealed class DxfImporter
    {
        public GcodeDocument Import(DXFDocument document)
        {
            GcodeDocument gcodeDocument = new GcodeDocument();

            foreach (Entity entity in document.Entities)
            {
                if (entity is DXFLibrary.Line dxfLine)
                {
                    ShapeLibrary.Point from = new ShapeLibrary.Point(dxfLine.Start.X.Value, dxfLine.Start.Y.Value, dxfLine.Start.Z.Value);
                    ShapeLibrary.Point to = new ShapeLibrary.Point(dxfLine.End.X.Value, dxfLine.End.Y.Value, dxfLine.End.Z.Value);
                    gcodeDocument.Add(new LinearMove(from, to));
                }
            }

            return gcodeDocument;
        }
    }
}
