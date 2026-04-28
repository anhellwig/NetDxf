using netDxf;
using netDxf.Blocks;
using netDxf.Entities;

Ellipse ellipse = new(Vector3.Zero, 2, 1)
{
    StartAngle = 350,
    EndAngle = 80,
    Rotation = 30
};

//Ellipse ellipse = new Ellipse {Center = new Vector3( 0.616, 0.933, 0.0), MajorAxis = 2, MinorAxis = 1, StartAngle = 30, EndAngle = 160, Rotation = 30};
Block block = new("MyBlock");
block.Entities.Add(ellipse);

Insert insert = new(block)
{
    //Position = new Vector3(12,22,4),
    //Scale = new Vector3(-1.25,0.75,1),
    Scale = new Vector3(1, -1, 2),
    Rotation = 30,
    //Normal = new Vector3(1, 1, 1)
};

DxfDocument doc = new();
doc.Entities.Add(insert);
List<EntityObject> entities = insert.Explode();
doc.Entities.Add(entities);
doc.Save("test.dxf");
