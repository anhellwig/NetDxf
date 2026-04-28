using netDxf;
using netDxf.Entities;

Line line = new(new Vector3(0, 0, 0), new Vector3(100, 100, 0))
{
    Color = AciColor.Yellow
};

Line line2 = new(new Vector3(0, 100, 0), new Vector3(100, 0, 0))
{
    IsVisible = false
};

DxfDocument dxf = new();
dxf.Entities.Add(line);
dxf.Entities.Add(line2);
dxf.Save("object visibility.dxf");
dxf = DxfDocument.Load("object visibility.dxf");
dxf.Save("object visibility 2.dxf");
