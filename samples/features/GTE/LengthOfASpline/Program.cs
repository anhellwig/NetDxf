using netDxf;
using netDxf.Entities;
using netDxf.GTE;

short degree = 2;

Vector3[] controls =
[
    new(0,0,0),
    new(10,40,0),
    new(20,0,0),
    new(30,-10,0),
    new(40,20,0),
    new(50,-10,0),
    new(60,0,0),
    new(70,40,0),
    new(80,0,0)
];

BasisFunctionInput input = new(controls.Length, degree);
BSplineCurve curve = new(input, controls);
double totalLength = curve.GetTotalLength();


int precision = 100;
double step = 1.0 / (precision - 1);
double approxLengthBySubdivision = 0.0;
Vector3[] vertexes = new Vector3[precision];
Vector3 prevVertex = curve.GetPosition(0);
for (int i = 1; i < precision; i++)
{
    Vector3 vertex = curve.GetPosition(i * step);
    approxLengthBySubdivision += Vector3.Distance(prevVertex, vertex);
    prevVertex = vertex;
    vertexes[i] = vertex;
}

double diffSum = totalLength - approxLengthBySubdivision;

Polyline3D polyline = new(vertexes)
{
    Color = AciColor.Blue
};

Spline spline = new(controls, null, degree)
{
    Color = AciColor.Yellow
};

DxfDocument doc = new();

doc.Entities.Add(spline);
doc.Entities.Add(polyline);

doc.Save("test.dxf");
