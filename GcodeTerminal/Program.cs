using GcodeLibrary;
using GcodeLibrary.Dxf;
using GcodeLibrary.Export;
using System;
using ShapeLibrary;
using DXFLibrary;

namespace GcodeCreator
{
    class Program
    {
        static void Main(string[] args)
        {
            GcodeDocument gc = new GcodeDocument();
            gc.Add(new Dwell(150));
            gc.Add(new RapidMove(new Point(0, 0, 5), new Point(10, 10, 0)));
            gc.Add(new LinearMove(new Point(0, 0, 0), new Point(10, 10, 0)));

            GcodeWriter writer = new GcodeWriter();
            writer.Write(gc, Console.Out);

            DXFDocument dxfDocument = new DXFDocument();
            dxfDocument.Load("test.dwg");

            DxfImporter importer = new DxfImporter();
            gc = importer.Import(dxfDocument);
        }
    }
}
