using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Vector3 center = new(1, 2, 0);
double radius = 2.42548;
Arc arc = new(center, radius, -30, 60);
//arc.Normal = new Vector3(1, 1, 1);
DimensionStyle myStyle = new("MyStyle");

Angular3PointDimension dim = new(arc, 5, myStyle);
dxf.Entities.Add(arc);
dxf.Entities.Add(dim);
dxf.Save("angular 3 point dimension.dxf");

dxf = DxfDocument.Load("angular 3 point dimension.dxf");
