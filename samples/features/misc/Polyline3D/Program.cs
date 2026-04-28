using netDxf;
using netDxf.Entities;
using netDxf.Header;

DxfDocument dxf = new();
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
Polyline3D poly = new();
poly.Vertexes.Add(new Vector3(0, 0, 0));
poly.Vertexes.Add(new Vector3(10, 10, 0));
poly.Vertexes.Add(new Vector3(20, 0, 0));
poly.Vertexes.Add(new Vector3(30, 10, 0));
dxf.Entities.Add(poly);

dxf.Save("polyline3D.dxf");
