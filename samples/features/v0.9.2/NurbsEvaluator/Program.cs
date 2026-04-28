using netDxf;
using netDxf.Entities;
using netDxf.Tables;

Layer splines = new("Splines")
{
    Color = AciColor.Blue
};

Layer result = new("Nurbs evaluator")
{
    Color = AciColor.Red
};

Vector3[] ctrlPoints =
[
    new(0, 0, 0),
    new(25, 50, 50),
    new(50, 0, 100),
    new(75, 50, 50),
    new(100, 0, 0)
];

double[] weigths1 =
[
    1.0, 2.0, 3.0, 4.0, 5.0
];

// the constructor will generate a uniform knot vector 
Spline openSpline = new(ctrlPoints, weigths1, 3) { Layer = splines };

Vector3[] ctrlPointsClosed =
[
    new(0, 0, 0),
    new(25, 50, 0),
    new(50, 0, 0),
    new(75, 50, 0),
    new(100, 0, 0),
    new(0, 0, 0) // closed spline non periodic we repeat the last control point
];
Spline closedNonPeriodicSpline = new(ctrlPointsClosed, null, 3) { Layer = splines };

// the periodic spline will generate a periodic (unclamped) closed curve,
// as far as my tests have gone not all programs handle them correctly, most of them only handle clamped splines
Spline closedPeriodicSpline = new(ctrlPoints, null, 4, true) { Layer = splines };
// always use spline vertex weights of 1.0 (default value) looks like that AutoCAD does not handle them correctly for periodic splines,
// but they work fine for non periodic splines
closedPeriodicSpline.SetUniformWeights(1.0);

// manually defining the control points and the knot vector (example a circle created with nurbs)
Vector3[] circle =
[
    new(50, 0, 0),
    new(100, 0, 0),
    new(100, 100, 0),
    new(50, 100, 0),
    new(0, 100, 0),
    new(0, 0, 0),
    new(50, 0, 0) // repeat the first point to close the circle
];

double[] weigths2 =
[
    1.0, 0.5, 0.5, 1.0, 0.5, 0.5, 1.0
];

// the number of knots must be control points number + degree + 1
// Conics are 2nd degree curves
List<double> knots = [0.0, 0.0, 0.0, 1.0 / 4.0, 1.0 / 2.0, 1.0 / 2.0, 3.0 / 4.0, 1.0, 1.0, 1.0];
Spline splineCircle = new(circle, weigths2, knots, 2, false) { Layer = splines };

DxfDocument dxf = new();
// we will convert the Spline to a Polyline
Polyline3D pol;

//dxf.Entities.Add(openSpline);
//pol = openSpline.ToPolyline3D(100);
//pol.Layer = result;
//dxf.Entities.Add(pol);

//dxf.Entities.Add(closedNonPeriodicSpline);
//pol = closedNonPeriodicSpline.ToPolyline3D(100);
//pol.Layer = result;
//dxf.Entities.Add(pol);

dxf.Entities.Add(closedPeriodicSpline);
pol = closedPeriodicSpline.ToPolyline3D(100);
pol.Layer = result;
dxf.Entities.Add(pol);

//dxf.Entities.Add(splineCircle);
//pol = splineCircle.ToPolyline3D(100);
//pol.Layer = result;
//dxf.Entities.Add(pol);

dxf.Save("test.dxf");

DxfDocument doc = DxfDocument.Load("test.dxf");
doc.Save("test.dxf");
