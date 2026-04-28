using netDxf;
using netDxf.Entities;

DxfDocument dxf = new();

//Line line = new Line(new Vector3(0, 0, 0), new Vector3(2 * Math.Cos(Math.PI / 4),2 * Math.Cos(Math.PI / 4), 0));

//dxf.Entities.Add(line);

//Line line2 = new Line(new Vector3(0, 0, 0), new Vector3(0, -2, 0));
//dxf.Entities.Add(line2);

//Arc arc=new Arc(Vector3.Zero,2,45,270);
//dxf.Entities.Add(arc);

Ellipse ellipse = new(new Vector3(2, 2, 0), 5, 3)
{
    Rotation = 30,
    Normal = new Vector3(1, 1, 1),
    Thickness = 2
};
dxf.Entities.Add(ellipse);

Ellipse ellipseArc = new(new Vector3(2, 10, 0), 5, 3)
{
    StartAngle = -45,
    EndAngle = 45
};
dxf.Entities.Add(ellipseArc);

dxf.Save("ellipse.dxf");
dxf = new DxfDocument();
dxf = DxfDocument.Load("ellipse.dxf");

DxfDocument load = DxfDocument.Load("test ellipse.dxf");
load.Save("saved test ellipse.dxf");
