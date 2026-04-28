using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = DxfDocument.Load("block sample.dxf");
dxf.Save("block sample1.dxf");

DxfDocument dxf2 = new();
dxf2.Entities.Add(dxf.Entities.Inserts.ElementAt(0));
dxf2.Save("block sample2.dxf");

dxf.Save("clean2.dxf");
dxf = DxfDocument.Load("clean.dxf");
dxf.Save("clean1.dxf");

// open a dxf saved with autocad
dxf = DxfDocument.Load("sample.dxf");
dxf.Save("sample4.dxf");

Line cadLine = dxf.Entities.Lines.ElementAt(0);
Layer layer = new("netLayer")
{
    Color = AciColor.Yellow
};

Line line = new(new Vector2(20, 40), new Vector2(100, 200))
{
    Layer = layer
};
// add a new entity to the document
dxf.Entities.Add(line);

dxf.Save("sample2.dxf");

DxfDocument dxf3 = new();
dxf3.Entities.Add(cadLine);
dxf3.Entities.Add(line);
dxf3.Save("sample3.dxf");
