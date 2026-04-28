using netDxf;
using netDxf.Entities;
using netDxf.Header;

List<Polyline2DVertex> vertexes =
[
    new Polyline2DVertex(new Vector2(0, 0)),
    new Polyline2DVertex(new Vector2(0, 150)),
    new Polyline2DVertex(new Vector2(150, 150)),
    new Polyline2DVertex(new Vector2(150, 0))
];

Polyline2D pol = new(vertexes, true);


Line line1 = new(new Vector2(0, 0), new Vector2(0, 150));
Line line2 = new(new Vector2(0, 150), new Vector2(150, 150));
Line line3 = new(new Vector2(150, 150), new Vector2(150, 0));
Line line4 = new(new Vector2(150, 0), new Vector2(0, 0));

AciColor color = new(63, 79, 127);
//HatchGradientPattern gradient = new (AciColor.Red, 0.75, HatchGradientPatternType.Linear);
HatchGradientPattern gradient = new(color, AciColor.Blue, HatchGradientPatternType.Linear)
{
    Angle = 30
};

List<HatchBoundaryPath> boundary =
[
    new HatchBoundaryPath(new List<EntityObject> {pol})
];
Hatch hatch = new(gradient, boundary, true);

// gradients are only supported for AutoCad2004 and later
DxfDocument dxf = new(DxfVersion.AutoCad2004);
dxf.Entities.Add(hatch);
dxf.Save("gradient test.dxf");

//DxfDocument dxf2 = DxfDocument.Load("gradient test.dxf");

//dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2000;

//dxf.Save("gradient test 2000.dxf");
