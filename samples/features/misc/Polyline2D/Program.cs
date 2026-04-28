using netDxf;
using netDxf.Entities;

DxfDocument dxf = new();

Polyline2D poly = new();
poly.Vertexes.Add(new Polyline2DVertex(0, 0));
poly.Vertexes.Add(new Polyline2DVertex(10, 10));
poly.Vertexes.Add(new Polyline2DVertex(20, 0));
poly.Vertexes.Add(new Polyline2DVertex(30, 10));
poly.SetConstantWidth(2);
//poly.IsClosed = true;
dxf.Entities.Add(poly);

dxf.Save("polyline2D.dxf");

dxf = DxfDocument.Load("polyline2D.dxf");
