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

Ellipse ellipse = new(Vector3.Zero, 16, 10)
{
    Rotation = 0,
    StartAngle = 0,
    EndAngle = 180
};

Polyline2D poly2 = new();
poly2.Vertexes.Add(new Polyline2DVertex(-8, 0));
poly2.Vertexes.Add(new Polyline2DVertex(0, -4));
poly2.Vertexes.Add(new Polyline2DVertex(8, 0));

//Arc arc = new Arc(Vector3.Zero,8,180,0);
//Line line =new Line(new Vector3(8,0,0), new Vector3(-8,0,0));

List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath(new List<EntityObject> {poly}),
    new HatchBoundaryPath(new List<EntityObject> {poly2, ellipse})
];

Hatch hatch = new(HatchPattern.Line, boundary, true);
hatch.Pattern.Angle = 45;
//dxf.Entities.Add(poly);
//dxf.Entities.Add(ellipse);
////dxf.Entities.Add(arc);
////dxf.Entities.Add(line);
//dxf.Entities.Add(poly2);
dxf.Entities.Add(hatch);

dxf.Save("hatchTest3.dxf");
