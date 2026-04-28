using netDxf;
using netDxf.Entities;

DxfDocument dxf = new();

Solid solid = new()
{
    FirstVertex = new Vector2(0, 0),
    SecondVertex = new Vector2(1, 0),
    ThirdVertex = new Vector2(0, 1),
    FourthVertex = new Vector2(1, 1)
};
dxf.Entities.Add(solid);

dxf.Save("solid.dxf");
//dxf = DxfDocument.Load("solid.dxf");
//dxf.Save("solid.dxf");
