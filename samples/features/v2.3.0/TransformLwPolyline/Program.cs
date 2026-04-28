using netDxf;
using netDxf.Blocks;
using netDxf.Entities;

double bulge = -Math.Tan(Math.PI / 8);
Polyline2DVertex p1 = new(-100, 75, bulge);
Polyline2DVertex p2 = new(-75, 100, 0);
Polyline2DVertex p3 = new(75, 100, bulge);
Polyline2DVertex p4 = new(100, 75, 0);
Polyline2DVertex p5 = new(100, -75, bulge);
Polyline2DVertex p6 = new(75, -100, 0);
Polyline2DVertex p7 = new(-75, -100, bulge);
Polyline2DVertex p8 = new(-100, -75, 0);

Polyline2D poly = new([p1, p2, p3, p4, p5, p6, p7, p8], true);
//poly.Normal = Vector3.UnitX;
poly.TransformBy(Matrix3.RotationZ(30 * MathHelper.DegToRad), Vector3.Zero);

Block block = new("MyBlock");
block.Entities.Add(poly);

Insert insert = new(block)
{
    //Position = new Vector3(12,22,4),
    //Scale = new Vector3(1.25,0.75,1),
    Scale = new Vector3(1, 2, 3),
    Rotation = 30,
    //Normal = new Vector3(1,1,1),
};

DxfDocument doc = new();
//doc.Entities.Add(poly);
doc.Entities.Add(insert);
List<EntityObject> entities = insert.Explode();
doc.Entities.Add(entities);
doc.Save("test.dxf");
