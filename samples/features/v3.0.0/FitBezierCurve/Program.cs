using netDxf;
using netDxf.Entities;

// list of point that the Spline must pass through
List<Vector3> fitPoints =
[
    new Vector3(0, 0, 0),
    new Vector3(5, 5, 0),
    new Vector3(10, 0, 0),
    new Vector3(15, -5, 0),
    new Vector3(20, 0, 0)
];

// initializing a Spline from a set of fit points will create as set of cubic bezier curves that passes through those points
// the resulting curves will be used to create the Spline (see the BezierCurve sample).
//Spline spline = new Spline(curves);
Spline spline = new(fitPoints)
{    
    Color = AciColor.Blue
};
DxfDocument doc = new();
doc.Entities.Add(spline);

// testing that the result is the same
List<BezierCurveCubic> curves = BezierCurveCubic.CreateFromFitPoints(fitPoints);
foreach (BezierCurveCubic curve in curves)
{
    doc.Entities.Add(new Polyline3D(curve.PolygonalVertexes(10)) { Color = AciColor.Yellow });
}

doc.Save("test.dxf");

DxfDocument dxf = DxfDocument.Load("test.dxf");
dxf.Save("test.dxf");
