using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// list of vertices of the PolyfaceMesh
List<Vector3> vertexes =
[
    new Vector3(0, 0, 0),
    new Vector3(10, 0, 0),
    new Vector3(10, 10, 0),
    new Vector3(5, 15, 0),
    new Vector3(0, 10, 0)
];

// list of face indexes of the PolyfaceMesh
List<short[]> faces =
[
    [1, 2, -3],
    [-1, 3, -4],
    [-1, 4, 5]
];

// directly initializing the faces of the PolyfaceMesh
//List<PolyfaceMeshFace> faces = new List<PolyfaceMeshFace>
//{
//    new PolyfaceMeshFace(new short[] {1, 2, -3, 5}) {Color = AciColor.Blue},
//    new PolyfaceMeshFace(new short[] {-5, 3, 4}) {Color = AciColor.Red}
//};

DxfDocument doc = new();
Layer layer2 = doc.Layers.Add(new Layer("layer2")
{
    Description = "One face of a polyface mesh.",
    Color = AciColor.Red
});
PolyfaceMesh mesh = new(vertexes, faces);
mesh.Faces[0].Layer = new Layer("layer1")
{
    Description = "Another face of the polyface mesh",
    Color = AciColor.Blue
};

// assign a new layer to the face
mesh.Faces[1].Layer = layer2; // assign an existing layer to the face
//mesh.Faces[0].Color = AciColor.Yellow; // PolyfaceMesh faces can also have their own color
//mesh.Faces[1].Color = AciColor.Green; // PolyfaceMesh faces can also have their own color
doc.Entities.Add(mesh);

doc.Save("test.dxf");

// Test
doc = DxfDocument.Load("test.dxf");
doc.Save("test.dxf");
