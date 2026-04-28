using netDxf;
using netDxf.Entities;
using netDxf.GTE;

short degree = 3;
double radius = 20.0;
Vector3[] sampleData = new Vector3[100];
Random randomDesviation = new();

double step = Math.PI / (sampleData.Length - 1);
for (int i = 0; i < sampleData.Length; i++)
{
    double angle = i * step;
    double desviation = randomDesviation.Next(-2, 2);
    double sin = (radius + desviation) * Math.Sin(angle);
    double cos = (radius + desviation) * Math.Cos(angle);
    sampleData[i] = new Vector3(cos, sin, 0.0);
}

Spline splineFull = new(sampleData, null, degree)
{
    Color = AciColor.Blue
};

// will use 10 controls to approximate a curve that averages the points of the sample data
int numOutControls = 10;
BSplineCurveFit curveFit = new(sampleData, degree, numOutControls);
Spline splineFit = new(curveFit.ControlData, null, degree)
{
    Color = AciColor.Red
};

DxfDocument doc = new();
doc.Entities.Add(splineFull);
doc.Entities.Add(splineFit);
doc.Save("test.dxf");
