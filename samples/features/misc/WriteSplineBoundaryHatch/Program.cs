using netDxf;
using netDxf.Entities;
using netDxf.Header;

Vector3[] ctrlPoints =
[
    new(0, 0, 0),
    new(25, 50, 0),
    new(50, 0, 0),
    new(75, 50, 0),
    new(100, 0, 0)
];

// hatch with single closed spline boundary path
Spline spline = new(ctrlPoints, null, 3, true); // closed periodic

List<HatchBoundaryPath> boundary = [];

HatchBoundaryPath path = new(new List<EntityObject> { spline });
boundary.Add(path);
Hatch hatch = new(HatchPattern.Line, boundary, true);
hatch.Pattern.Angle = 45;
hatch.Pattern.Scale = 10;

DxfDocument dxf = new();
dxf.Entities.Add(hatch);
dxf.Entities.Add(spline);
dxf.Save("hatch closed spline.dxf");
dxf = DxfDocument.Load("hatch closed spline.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("hatch closed spline 2010.dxf");

// hatch boundary path with spline and line
Spline openSpline = new(ctrlPoints, null, 3);
Line line = new(ctrlPoints[0], ctrlPoints[ctrlPoints.Length - 1]);

List<HatchBoundaryPath> boundary2 = [];
HatchBoundaryPath path2 = new(new List<EntityObject> { openSpline, line });
boundary2.Add(path2);
Hatch hatch2 = new(HatchPattern.Line, boundary2, true);
hatch2.Pattern.Angle = 45;
hatch2.Pattern.Scale = 10;

DxfDocument dxf2 = new();
dxf2.Entities.Add(hatch2);
dxf2.Entities.Add(openSpline);
dxf2.Entities.Add(line);
dxf2.Save("hatch open spline.dxf");
dxf2 = DxfDocument.Load("hatch open spline.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf2.Save("hatch open spline 2010.dxf");
