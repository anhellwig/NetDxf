using netDxf;
using netDxf.Entities;
using netDxf.Header;

DxfDocument dxf = new(DxfVersion.AutoCad2010);

Polyline2D poly = new();
poly.Vertexes.Add(new Polyline2DVertex(-10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, 10));
poly.Vertexes.Add(new Polyline2DVertex(-10, 10));
poly.IsClosed = true;

List<HatchBoundaryPath> boundary = [new HatchBoundaryPath(new List<EntityObject> { poly })];
HatchGradientPattern pattern = new(AciColor.Yellow, AciColor.Blue, HatchGradientPatternType.Linear)
{
    Origin = new Vector2(120, -365)
};
Hatch hatch = new(pattern, boundary, true);
dxf.Entities.Add(hatch);

dxf.Save("HatchTest4.dxf");
dxf = DxfDocument.Load("HatchTest4.dxf");
dxf.Save("HatchTest4 copy.dxf");
