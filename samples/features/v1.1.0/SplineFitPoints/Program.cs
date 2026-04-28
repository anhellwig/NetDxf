using netDxf;
using netDxf.Entities;

// this will be the list of fit points, the resulting spline will pass through them.
List<Vector3> points =
[
    new Vector3(0, 0, 0),
    new Vector3(5, 5, 0),
    new Vector3(10, 0, 0),
    new Vector3(15, 5, 0),
    new Vector3(20, 0, 0),
    new Vector3(0, 0, 0)
];

// splines crated from a set of fit points are cubic curves (degree 3) and non periodic.
// to close the spline just repeat the last fit point.
// note: at the moment splines created this way cannot be used as a boundary path in a hatch, or converted to a polyline or to a list of vertexes,
// the control point information is not calculated when an spline is created using a list of fit points.
Spline spline = new(points)
{
    // to make the spline continuous at the end points we can adjust the start and end tangents.
    StartTangent = new Vector3(0, 1, 0),
    EndTangent = new Vector3(0, 1, 0)
};

DxfDocument doc = new();
doc.Entities.Add(spline);

Spline cloned = (Spline)spline.Clone();
cloned.Reverse();
doc.Entities.Add(cloned);


// and this is a spline created with control points
Vector3[] ctrlPoints =
[
    new(0, 0, 0),
    new(25, 50, 50),
    new(50, 0, 100),
    new(75, 50, 50),
    new(100, 0, 0)
];

double[] weights =
[
    1.0, 2.0, 3.0, 4.0, 5.0
];

// the constructor will generate a uniform knot vector 
Spline openSpline = new(ctrlPoints, weights, 3);
Spline cloned2 = (Spline)openSpline.Clone();

cloned2.Reverse();
doc.Entities.Add(openSpline);
doc.Entities.Add(cloned2);

doc.Save("SplineFitPoints.dxf");

DxfDocument dxf = DxfDocument.Load("SplineFitPoints.dxf");
dxf.Save("SplineFitPoints.dxf");
