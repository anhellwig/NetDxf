using netDxf;
using netDxf.Entities;

DxfDocument dxf = new();

Vector3 center = new(1, 8, -7);
Vector3 normal = new(1, 1, 1);

Circle circle = new(center, 7.5)
{
    Normal = normal
};

Arc arc = new(center, 5, -45, 45)
{
    Normal = normal
};

Ellipse ellipse = new(center, 15, 7.5)
{
    Rotation = 35,
    Normal = normal
};

Ellipse ellipseArc = new(center, 10, 5)
{
    StartAngle = 315,
    EndAngle = 45,
    Rotation = 35,
    Normal = normal
};

dxf.Entities.Add(circle);
dxf.Entities.Add(circle.ToPolyline2D(10));

dxf.Entities.Add(arc);
dxf.Entities.Add(arc.ToPolyline2D(10));

dxf.Entities.Add(ellipse);
dxf.Entities.Add(ellipse.ToPolyline2D(10));

dxf.Entities.Add(ellipseArc);
dxf.Entities.Add(ellipseArc.ToPolyline2D(10));

dxf.Save("to polyline.dxf");

dxf = DxfDocument.Load("to polyline.dxf");

dxf.Save("to polyline2.dxf");
