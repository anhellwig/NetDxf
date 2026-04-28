using netDxf;
using netDxf.Entities;

HatchPattern pattern = HatchPattern.Load("hatch\\acad.pat", "ESCHER");
pattern.Scale = 1.5;
pattern.Angle = 30;

Polyline2D poly = new();
poly.Vertexes.Add(new Polyline2DVertex(-10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, 10));
poly.Vertexes.Add(new Polyline2DVertex(-10, 10));
poly.IsClosed = true;

List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath(new List<EntityObject> {poly})
];
Hatch hatch = new(pattern, boundary, true);

DxfDocument dxf = new();
dxf.Entities.Add(poly);
dxf.Entities.Add(hatch);
dxf.Save("complexhatch.dxf");

DxfDocument dxf2 = DxfDocument.Load("complexhatch.dxf");
dxf2.Save("complexhatch2.dxf");
