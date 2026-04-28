using netDxf;
using netDxf.Entities;

Line line1 = new(new Vector2(-1, -1), new Vector2(1, 1));
Line line2 = new(new Vector2(-1, 1), new Vector2(1, -1));
Circle circle = new(Vector2.Zero, 0.5);

Wipeout wipeout1 = new(new Vector2(-1.5, -0.25), new Vector2(1.5, 0.25)); // a rectangular wipeout defined from two opposite corners
//Wipeout wipeout1 = new Wipeout(-1.5, -0.25, 3.0, 0.5); // a rectangular wipeout defined by its bottom-left corner and its width and height
//Wipeout wipeout1 = new Wipeout(new List<Vector2>{new Vector2(-1.5, 0.25), new Vector2(1.5, 0.25), new Vector2(1.5, -0.25), new Vector2(-1.5, -0.25)}); // a polygonal wipeout

List<Vector2> vertexes =
[
    new Vector2(-30, 30),
    new Vector2(-20, 60),
    new Vector2(-10, 40),
    new Vector2(10, 70),
    new Vector2(30, 20)
];

Wipeout wipeout2 = new(vertexes);
// optionally you can set the normal and elevation
//wipeout1.Normal = new Vector3(1.0);
//wipeout1.Elevation = 10;
DxfDocument doc = new();
doc.Entities.Add(line1);
doc.Entities.Add(line2);
doc.Entities.Add(circle);
doc.Entities.Add(wipeout1);
doc.Entities.Add(wipeout2);

doc.Save("wipeout.dxf");

DxfDocument test = DxfDocument.Load("wipeout.dxf");
test.Save("test.dxf");
