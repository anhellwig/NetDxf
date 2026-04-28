using netDxf;
using netDxf.Entities;
using netDxf.GTE;

// number of vertexes along the mesh local X axis
short u = 6;
// number of vertexes along the mesh local Y axis
short v = 4;

// array of vertexes
Vector3[] controls = new Vector3[u * v];
// first row (local X axis)
controls[0] = new Vector3(0, 0, 0);
controls[1] = new Vector3(10, 0, 10);
controls[2] = new Vector3(20, 0, 0);
controls[3] = new Vector3(30, 0, 10);
controls[4] = new Vector3(40, 0, 0);
controls[5] = new Vector3(50, 0, 10);

// second row (local X axis)
controls[6] = new Vector3(0, 10, 10);
controls[7] = new Vector3(10, 10, 0);
controls[8] = new Vector3(20, 10, 10);
controls[9] = new Vector3(30, 10, 0);
controls[10] = new Vector3(40, 10, 10);
controls[11] = new Vector3(50, 10, 0);

// third row (local X axis)
controls[12] = new Vector3(0, 20, 0);
controls[13] = new Vector3(10, 20, 10);
controls[14] = new Vector3(20, 20, 0);
controls[15] = new Vector3(30, 20, 10);
controls[16] = new Vector3(40, 20, 0);
controls[17] = new Vector3(50, 20, 10);

// fourth row (local X axis)
controls[18] = new Vector3(0, 30, 10);
controls[19] = new Vector3(10, 30, 0);
controls[20] = new Vector3(20, 30, 10);
controls[21] = new Vector3(30, 30, 0);
controls[22] = new Vector3(40, 30, 10);
controls[23] = new Vector3(50, 30, 0);

// array of weights
double[] weights = new double[controls.Length];
for (int i = 0; i < weights.Length; i++)
{
    weights[i] = 1.0;
}

BasisFunctionInput input0 = new(u, 3);
BasisFunctionInput input1 = new(v, 3);
NURBSSurface surface = new(input0, input1, controls, weights);


short precisionU = (short)(10 * u);
short precisionV = (short)(10 * v);
double stepU = 1.0 / (precisionU - 1);
double stepV = 1.0 / (precisionV - 1);

Vector3[] vertexes = new Vector3[precisionU * precisionV];
for (int i = 0; i < precisionV; i++)
{
    for (int j = 0; j < precisionU; j++)
    {
        vertexes[i * precisionU + j] = surface.GetPosition(j * stepU, i * stepV);
    }
}

PolygonMesh controlMesh = new(u, v, controls) { Color = AciColor.Blue };

Vector3 test1 = controlMesh.GetVertex(1, 2);
Vector3 test2 = surface.GetControl(1, 2);


PolygonMesh pMesh = new(precisionU, precisionV, vertexes) { Color = AciColor.Red };

DxfDocument doc = new();
doc.Entities.Add(controlMesh);
doc.Entities.Add(pMesh);
doc.Save("test.dxf");
