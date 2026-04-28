using netDxf;
using netDxf.Entities;

// The solid vertexes are expressed in OCS (object coordinate system)
// Now they are stored as Vector2 to force all vertexes to lay on a plane, this is similar as how the Polyline2D works.
// The Z coordinate is controlled by the elevation property of the Solid.
Vector2 a = new(-1, -1);
Vector2 b = new(1, -1);
Vector2 c = new(-1, 1);
Vector2 d = new(1, 1);

Solid solid = new(a, b, c, d)
{
    Normal = new Vector3(1, 1, 0),

    Elevation = 2
};

DxfDocument doc = new();
doc.Entities.Add(solid);
doc.Save("SolidEntity.dxf");
