using netDxf;
using netDxf.Entities;
using netDxf.GTE;

int degree = 2;
short u = 20;
double stepU = 10.0;
short v = 10;
double stepV = 10.0;
Random deviation = new();
Vector3[] sampleData = new Vector3[u * v];
for (int i = 0; i < v; i++)
{
    for (int j = 0; j < u; j++)
    {
        sampleData[i * u + j] = new Vector3(j * stepU, i * stepV, deviation.Next(-1, 1) * deviation.NextDouble() * 10);
    }
}

BSplineSurfaceFit surfaceFit = new(degree, 10, u, degree, 10, v, sampleData);

PolygonMesh controlMesh = new(u, v, sampleData)
{
    Color = AciColor.Blue
};

PolygonMesh pMesh = new(10, 10, surfaceFit.ControlData)
{
    Color = AciColor.Red,
    SmoothType = PolylineSmoothType.Quadratic
};

DxfDocument doc = new();
doc.Entities.Add(controlMesh);
doc.Entities.Add(pMesh);
doc.Save("test.dxf");
