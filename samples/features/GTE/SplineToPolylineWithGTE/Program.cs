using netDxf;
using netDxf.Entities;
using netDxf.GTE;

short degree = 2;
bool closed = true;

List<Vector3> controls =
[
    new Vector3(0,0,0),
    new Vector3(10,10,0),
    new Vector3(20,0,0),
    new Vector3(30,10,0),
    new Vector3(40,0,0)
];

// periodic splines does not seems to be handled automatically in the Geometric Tools Library
// we need to change manually the knot vector of the input and wrap around the controls 
if (closed)
{
    for (int i = 0; i < degree; i++)
    {
        controls.Add(controls[i]);
    }
}

BasisFunctionInput input = new(controls.Count, degree);
BSplineCurve curve = new(input, controls.ToArray());

// change the knot vector to handle periodic splines
if (closed)
{
    double factor = 1.0 / (controls.Count - curve.BasisFunction.Degree);
    for (int i = 0; i < curve.BasisFunction.NumKnots; i++)
    {
        curve.BasisFunction.Knots[i] = (i - curve.BasisFunction.Degree) * factor;
    }
}

int precision = 100;
double step = closed ? 1.0 / precision : 1.0 / (precision - 1);
Vector3[] vertexes = new Vector3[precision];
for (int i = 0; i < precision; i++)
{
    vertexes[i] = curve.GetPosition(i * step);
}

Polyline3D polylineCurve = new(vertexes)
{
    IsClosed = closed,
    Color = AciColor.Blue
};

Vector3[] polVerts;
if (closed)
{
    polVerts = new Vector3[controls.Count - curve.BasisFunction.Degree];
    Array.Copy(controls.ToArray(), polVerts, controls.Count - curve.BasisFunction.Degree);
}
else
{
    polVerts = new Vector3[controls.Count];
    Array.Copy(controls.ToArray(), polVerts, controls.Count);
}

Polyline3D polyline = new(polVerts)
{
    IsClosed = closed,
    Color = AciColor.Red
};
if (degree == 2)
{
    polyline.SmoothType = PolylineSmoothType.Quadratic;
}

if (degree == 3)
{
    polyline.SmoothType = PolylineSmoothType.Cubic;
}

Spline spline = new(polVerts, null, degree, closed) { Color = AciColor.Yellow };

DxfDocument doc = new();
doc.Entities.Add(polylineCurve);
doc.Entities.Add(polyline);
doc.Entities.Add(spline);
doc.Save("test.dxf");
