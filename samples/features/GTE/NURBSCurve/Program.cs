using netDxf;
using netDxf.Entities;
using netDxf.GTE;

short degree = 2;

List<Vector3> controls =
[
    new Vector3(0,0,0),
    new Vector3(10,10,0),
    new Vector3(20,0,0),
    new Vector3(30,10,0),
    new Vector3(40,0,0)
];

double[] weights = new double[controls.Count];
double weigth = 0.1;
for (int i = 0; i < weights.Length; i++)
{
    weights[i] = weigth;
    weigth *= 5;
}

BasisFunctionInput input = new(controls.Count, degree);
NURBSCurve curve = new(input, controls.ToArray(), weights);

int precision = 100;
double step = 1.0 / (precision - 1.0);
Vector3[] vertexes = new Vector3[precision];
for (int i = 0; i < precision; i++)
{
    vertexes[i] = curve.GetPosition(i * step);
}

Spline spline = new(controls, weights, degree) { Color = AciColor.Blue };
Polyline3D polyline = new(vertexes) { Color = AciColor.Red };

DxfDocument doc = new();
doc.Entities.Add(spline);
doc.Entities.Add(polyline);
doc.Save("test.dxf");
