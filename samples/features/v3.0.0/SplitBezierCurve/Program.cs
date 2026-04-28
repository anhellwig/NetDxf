using netDxf;
using netDxf.Entities;

// this same procedure can be applied to quadratic bezier curves

// cubic bezier curve control points
List<Vector3> points =
[
    new Vector3(0, 0, 0),
    new Vector3(5,2,5),
    new Vector3(7,5,-5),
    new Vector3(15, -10, 0)
];

// create the bezier curve
BezierCurveCubic curveCubic = new(points);

// split the curve at parameter t = 0.25
BezierCurveCubic[] splitCurves = curveCubic.Split(0.25);

DxfDocument doc = new();

doc.Entities.Add(new Spline([splitCurves[0]]));
doc.Entities.Add(new Spline([splitCurves[1]]));

// original curve for testing
doc.Entities.Add(new Spline([curveCubic]) { Color = AciColor.Yellow });

doc.Save("test.dxf");
