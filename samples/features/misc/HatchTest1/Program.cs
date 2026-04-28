using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Polyline2D poly = new();
poly.Vertexes.Add(new Polyline2DVertex(-10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, -10));
poly.Vertexes.Add(new Polyline2DVertex(10, 10));
poly.Vertexes.Add(new Polyline2DVertex(-10, 10));
poly.Vertexes[2].Bulge = 1;
//poly.IsClosed = true;

Polyline2D poly2 = new();
poly2.Vertexes.Add(new Polyline2DVertex(-5, -5));
poly2.Vertexes.Add(new Polyline2DVertex(5, -5));
poly2.Vertexes.Add(new Polyline2DVertex(5, 5));
poly2.Vertexes.Add(new Polyline2DVertex(-5, 5));
poly2.Vertexes[1].Bulge = -0.25;
poly2.IsClosed = true;

Polyline2D poly3 = new();
poly3.Vertexes.Add(new Polyline2DVertex(-8, -8));
poly3.Vertexes.Add(new Polyline2DVertex(-6, -8));
poly3.Vertexes.Add(new Polyline2DVertex(-6, -6));
poly3.Vertexes.Add(new Polyline2DVertex(-8, -6));
poly3.IsClosed = true;

Line line = new(new Vector2(-10, -10), new Vector2(-10, 10));
List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath(new List<EntityObject> {line, poly}),
    //new HatchBoundaryPath(new List<EntityObject> {poly2}),
    //new HatchBoundaryPath(new List<EntityObject> {poly3}),
];

//Hatch hatch = new Hatch(HatchPattern.Line, boundary, true);
Hatch hatch = new(HatchPattern.Net, boundary, true)
{
    Layer = new Layer("hatch")
    {
        Color = AciColor.Red,
        Linetype = Linetype.Continuous
    }
};
hatch.Pattern.Angle = 30;
//hatch.Elevation = 52;
//hatch.Normal = new Vector3(1, 1, 0);
hatch.Pattern.Scale = 1 / hatch.Pattern.LineDefinitions[0].Delta.Y;
dxf.Entities.Add(hatch);
List<EntityObject> entities = hatch.CreateBoundary(true);

// if the hatch is associative DO NOT add the entities that make the contourn to the document it will be done automatically
//dxf.Entities.Add(entities);

dxf.Save("hatchTest1.dxf");
dxf = DxfDocument.Load("hatchTest1.dxf");
