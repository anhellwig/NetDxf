using netDxf;
using netDxf.Blocks;
using netDxf.Entities;

Circle circle = new() { Center = new Vector3(0, 0, 10), Radius = 2 };
Block block = new("MyBlock");
block.Entities.Add(circle);

Insert insert = new(block)
{
    //Position = new Vector3(12,22,4),
    //Scale = new Vector3(-1.25,0.75,1),
    Scale = new Vector3(1, 1, 2),
    //Rotation = 30,
    //Normal = new Vector3(1,1,1),
};

Circle circle2 = (Circle)circle.Clone();
circle2.Color = AciColor.Blue;
circle2.TransformBy(Matrix3.Scale(4, 4, 0), Vector3.Zero);

DxfDocument doc = new();
doc.Entities.Add(insert);
List<EntityObject> entities = insert.Explode();
doc.Entities.Add(entities);
doc.Entities.Add(circle2);
doc.Save("test.dxf");
