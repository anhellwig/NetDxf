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
poly.IsClosed = true;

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

List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath(new List<EntityObject> {poly}),
    new HatchBoundaryPath(new List<EntityObject> {poly2}),
    new HatchBoundaryPath(new List<EntityObject> {poly3}),
];

HatchPattern pattern = new("MyPattern", "A custom hatch pattern");
//HatchPattern pattern = new HatchPattern(null);

HatchPatternLineDefinition line1 = new()
{
    Angle = 45,
    Origin = Vector2.Zero,
    Delta = new Vector2(4, 4)
};
line1.DashPattern.Add(12);
line1.DashPattern.Add(-4);
pattern.LineDefinitions.Add(line1);

HatchPatternLineDefinition line2 = new()
{
    Angle = 135,
    Origin = new Vector2(2.828427125, 2.828427125),
    Delta = new Vector2(4, -4)
};
line2.DashPattern.Add(12);
line2.DashPattern.Add(-4);
pattern.LineDefinitions.Add(line2);

Hatch hatch = new(pattern, boundary, true)
{
    Layer = new Layer("hatch")
    {
        Color = AciColor.Red,
        Linetype = Linetype.Continuous
    }
};
hatch.Pattern.Angle = 0;
hatch.Pattern.Scale = 1;
dxf.Entities.Add(poly);
dxf.Entities.Add(poly2);
dxf.Entities.Add(poly3);
dxf.Entities.Add(hatch);

dxf.Save("hatchTest.dxf");
