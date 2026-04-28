using netDxf;
using netDxf.Entities;
using netDxf.Tables;

Line line = new(new Vector3(0, 0, 0), new Vector3(100, 100, 0))
{
    Color = new AciColor(152, 103, 136)
};
// by default a color initialized with rgb components will be exported as true color
// you can override this behavior with
// line.Color.UseTrueColor = false;

Layer layer = new("MyLayer")
{
    Color = new AciColor(157, 238, 17)
};
Line line2 = new(new Vector3(0, 100, 0), new Vector3(100, 0, 0))
{
    Layer = layer
};
DxfDocument dxf = new();
dxf.Entities.Add(line);
dxf.Entities.Add(line2);
dxf.Save("line true color.dxf");
dxf = DxfDocument.Load("line true color.dxf");
