using netDxf;
using netDxf.Entities;

// The Trace entity behaves exactly as the Solid, they have the same properties and have the same graphical representation.
// They are a different entity since in AutoCad they show as two distinct types of objects.
// In any case, it is recommended to always use the Solid in its place.
Vector2 a = new(-1, -1);
Vector2 b = new(1, -1);
Vector2 c = new(-1, 1);
Vector2 d = new(1, 1);

Trace trace = new(a, b, c, d)
{
    Normal = new Vector3(1, 1, 0),
    Elevation = 2
};

DxfDocument doc = new();
doc.Entities.Add(trace);
doc.Save("TraceEntity.dxf");
