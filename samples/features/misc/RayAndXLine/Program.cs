using netDxf;
using netDxf.Entities;

Ray ray = new(new Vector3(1, 1, 1), new Vector3(1, 1, 1));
XLine xline = new(Vector2.Zero, new Vector2(1, 1));

DxfDocument dxf = new();
dxf.Entities.Add(ray);
dxf.Entities.Add(xline);
dxf.Save("RayAndXLine.dxf");


dxf = DxfDocument.Load("RayAndXLine.dxf");
