using netDxf;
using netDxf.Entities;
using netDxf.GTE;

short degree = 3;
double radius = 20.0;
Vector3[] sampleData = new Vector3[100];

double step = Math.PI / (sampleData.Length - 1);
for (int i = 0; i < sampleData.Length; i++)
{
    double angle = i * step;
    double sin = radius * Math.Sin(angle);
    double cos = radius * Math.Cos(angle);
    sampleData[i] = new Vector3(cos, sin, 0.0);
}

Spline splineFull = new(sampleData, null, degree)
{
    Color = AciColor.Blue
};

// the control points will be reduced to a 10% of the original sampleData
double fraction = 0.1;
BSplineReduction reduceBSpline = new(sampleData, degree, fraction);
Spline splineReduced = new(reduceBSpline.ControlData, null, degree)
{
    Color = AciColor.Red
};

DxfDocument doc = new();
doc.Entities.Add(splineFull);
doc.Entities.Add(splineReduced);
doc.Save("test.dxf");
