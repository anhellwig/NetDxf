using netDxf;
using netDxf.Entities;

Polyline2D polyline = new(
    [
        new Polyline2DVertex(-5,-5),
        new Polyline2DVertex(-5,5),
        new Polyline2DVertex(0,0),
        new Polyline2DVertex(5,5),
        new Polyline2DVertex(5,-5)
    ], true)
{ Color = AciColor.Blue };

// move the entity somewhere
polyline.TransformBy(Matrix3.Identity, new Vector3(20, 20, 0));

// line of symmetry
Line mirrorLine = new(new Vector3(20, 5, 0), new Vector3(0, 15, 0)) { Color = AciColor.Yellow };
// mirror plane normal perpendicular to the symmetry line and the XY plane
Vector3 mirrorNormal = Vector3.CrossProduct(mirrorLine.Direction, Vector3.UnitZ);

// make a copy of the original entity
Polyline2D reflection = (Polyline2D)polyline.Clone();
reflection.Color = AciColor.Red;

// reflection matrix of a mirror plane given its normal and a point on the plane
Matrix4 reflectionMatrix = Matrix4.Reflection(mirrorNormal, mirrorLine.StartPoint);

// for a mirror plane that passes through the origin, you can also use
//Matrix3 reflectionMatrix = Matrix3.Reflection(mirrorNormal);

// mirror the copy of the original entity
reflection.TransformBy(reflectionMatrix);

DxfDocument doc = new();
doc.Entities.Add(polyline);
doc.Entities.Add(mirrorLine);
doc.Entities.Add(reflection);

doc.Save("test.dxf");
