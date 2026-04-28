using netDxf;
using netDxf.Entities;

// this sample uses cubic bezier curves
// this same procedure can be done with a quadratic bezier curves

// cubic bezier control points (degree = number of control points - 1)
List<Vector3> points1 =
[
    new Vector3(0,0,0),
    new Vector3(5,5,0),
    new Vector3(10,5,0),
    new Vector3(15,0,0)
];

// cubic bezier control points (degree = number of control points - 1)
List<Vector3> points2 =
[
    new Vector3(15,0,0),
    new Vector3(20,-5,0),
    new Vector3(25,-5,0),
    new Vector3(30,0,0)
];

// create the cubic bezier curves
BezierCurveCubic curve1 = new(points1);
BezierCurveCubic curve2 = new(points2);

// create a polyline from a bezier curve given a precision of 10
Polyline3D polyline1 = new(curve1.PolygonalVertexes(10))
{
    Color = AciColor.Blue
};

// create a polyline from a bezier curve given a precision of 10
Polyline3D polyline2 = new(curve2.PolygonalVertexes(10))
{
    Color = AciColor.Red
};

// create a Spline from a set of concatenated cubic bezier curves
// the end point point of the previous curve should be the start point of the next
Spline spline1 = new([curve1, curve2])
{
    Color = AciColor.Yellow
};
DxfDocument doc = new();
doc.Entities.Add(spline1);
doc.Entities.Add(polyline1);
doc.Entities.Add(polyline2);
doc.Save("test.dxf");
