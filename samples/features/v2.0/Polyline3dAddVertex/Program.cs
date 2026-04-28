using netDxf;
using netDxf.Blocks;
using netDxf.Entities;

List<Vector3> vertexes =
[
    new Vector3(-1,-1,-1),
    new Vector3(-1,1,-0.5),
    new Vector3(1,1,0),
    new Vector3(1,-1,0.5)
];

Polyline3D poly = new(vertexes);

Block block = new("MyBlock");
block.Entities.Add(poly);

DxfDocument doc = new();
doc.Entities.Add(new Insert(block));
Polyline3D poly2 = (Polyline3D)poly.Clone();
doc.Entities.Add(poly2);

// both polylines were added to the document now it is safe to add new vertexes to the polyline without the document failing to save.
poly.Vertexes.Add(new Vector3(-1, -1, 1));
poly2.Vertexes.Add(new Vector3(-1, -1, 1));

doc.Save("test.dxf");
