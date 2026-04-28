using netDxf;
using netDxf.Entities;

short u = 4;
short v = 4;

//Vector3[] controls =
//{
//    new Vector3(0, 0, 0),
//    new Vector3(10, 0, 10),
//    new Vector3(20, 0, 10),
//    new Vector3(30, 0, 0),

//    new Vector3(0, 10, 0),
//    new Vector3(10, 10, 10),
//    new Vector3(20, 10, 10),
//    new Vector3(30, 10, 0),

//    new Vector3(0, 20, 0),
//    new Vector3(10, 20, 10),
//    new Vector3(20, 20, 10),
//    new Vector3(30, 20, 0),

//    new Vector3(0, 30, 0),
//    new Vector3(10, 30, 10),
//    new Vector3(20, 30, 10),
//    new Vector3(30, 30, 0),
//};

//Vector3[] controls =
//{
//    new Vector3(0, 0, 0),
//    new Vector3(10, 0, 0),
//    new Vector3(20, 0, 0),
//    new Vector3(30, 0, 0),

//    new Vector3(0, 10, 10),
//    new Vector3(10, 10, 10),
//    new Vector3(20, 10, 10),
//    new Vector3(30, 10, 10),

//    new Vector3(0, 20, 10),
//    new Vector3(10, 20, 10),
//    new Vector3(20, 20, 10),
//    new Vector3(30, 20, 10),

//    new Vector3(0, 30, 0),
//    new Vector3(10, 30, 0),
//    new Vector3(20, 30, 0),
//    new Vector3(30, 30, 0),
//};

Vector3[] controls =
[
    new(0, 0, 0),
    new(10, 0, 10),
    new(20, 0, 10),
    new(30, 0, 0),

    new(0, 10, 10),
    new(10, 10, 10),
    new(20, 10, 10),
    new(30, 10, 10),

    new(0, 20, 10),
    new(10, 20, 10),
    new(20, 20, 10),
    new(30, 20, 10),

    new(0, 30, 0),
    new(10, 30, 10),
    new(20, 30, 10),
    new(30, 30, 0),
];

//// number of vertexes along the mesh local X axis
//short u = 6;
//// number of vertexes along the mesh local Y axis
//short v = 4;

//// array of vertexes
//Vector3[] vertexes = new Vector3[u * v];
//// first row (local X axis)
//vertexes[0] = new Vector3(0,0,0);
//vertexes[1] = new Vector3(10,0,10);
//vertexes[2] = new Vector3(20,0,0);
//vertexes[3] = new Vector3(30,0,10);
//vertexes[4] = new Vector3(40,0,0);
//vertexes[5] = new Vector3(50,0,10);

//// second row (local X axis)
//vertexes[6] = new Vector3(0,10,10);
//vertexes[7] = new Vector3(10,10,0);
//vertexes[8] = new Vector3(20,10,10);
//vertexes[9] = new Vector3(30,10,0);
//vertexes[10] = new Vector3(40,10,10);
//vertexes[11] = new Vector3(50,10,0);

//// third row (local X axis)
//vertexes[12] = new Vector3(0,20,0);
//vertexes[13] = new Vector3(10,20,10);
//vertexes[14] = new Vector3(20,20,0);
//vertexes[15] = new Vector3(30,20,10);
//vertexes[16] = new Vector3(40,20,0);
//vertexes[17] = new Vector3(50,20,10);

//// fourth row (local X axis)
//vertexes[18] = new Vector3(0,30,10);
//vertexes[19] = new Vector3(10,30,0);
//vertexes[20] = new Vector3(20,30,10);
//vertexes[21] = new Vector3(30,30,0);
//vertexes[22] = new Vector3(40,30,10);
//vertexes[23] = new Vector3(50,30,0);

PolygonMesh pMesh = new(u, v, controls)
{
    Color = AciColor.Blue,
    DensityU = (short)(5 * u),
    DensityV = (short)(5 * v),
    IsClosedInU = true,
    IsClosedInV = true,
    SmoothType = PolylineSmoothType.Quadratic
};

// the Mesh entity doesn't have the restrictions the PolygonMesh has
// you can create smoothed polygon meshes with higher densities that the ones allowed by the polygon mesh
Mesh mesh = pMesh.ToMesh(60 * u, 60 * v);
mesh.Color = AciColor.Red;

DxfDocument doc = new();
doc.Entities.Add(pMesh);
doc.Entities.Add(mesh);
doc.Save("test.dxf");
