using netDxf;
using netDxf.Entities;

DxfDocument dxf = new();

Polyline2D poly = new();
poly.Vertexes.Add(new Polyline2DVertex(-10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, 10));
poly.Vertexes.Add(new Polyline2DVertex(-10, 10));
poly.Vertexes[2].Bulge = 1;
poly.IsClosed = true;

Circle circle = new(Vector3.Zero, 5);

Ellipse ellipse = new(Vector3.Zero, 16, 10)
{
    Rotation = 30
};
List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath(new List<EntityObject> {poly}),
    new HatchBoundaryPath(new List<EntityObject> {circle}),
    new HatchBoundaryPath(new List<EntityObject> {ellipse})
];

Hatch hatch = new(HatchPattern.Line, boundary, false);
hatch.Pattern.Angle = 150;
hatch.Pattern.Scale = 5;
//hatch.Normal = new Vector3(1,1,1);
//hatch.Elevation = 23;
//dxf.Entities.Add(poly);
//dxf.Entities.Add(circle);
//dxf.Entities.Add(ellipse);
dxf.Entities.Add(hatch);
hatch.CreateBoundary(true);
dxf.Save("hatchTest2.dxf");
dxf = DxfDocument.Load("hatchTest2.dxf");
dxf.Save("hatchTest2 copy.dxf");
