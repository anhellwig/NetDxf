using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;

// nested blocks

DxfDocument dxf = new();

Block nestedBlock = new("Nested block");
nestedBlock.Entities.Add(new Line(new Vector3(-5, -5, 0), new Vector3(5, 5, 0)));
nestedBlock.Entities.Add(new Line(new Vector3(5, -5, 0), new Vector3(-5, 5, 0)));

Insert nestedInsert = new(nestedBlock, new Vector3(0, 0, 0)); // the position will be relative to the position of the insert that nest it

Circle circle = new(Vector3.Zero, 5)
{
    Layer = new Layer("circle")
};
circle.Layer.Color.Index = 2;
Block block = new("MyBlock");
block.Entities.Add(circle);
block.Entities.Add(nestedInsert);

Insert insert = new(block, new Vector3(5, 5, 5))
{
    Layer = new Layer("insert")
};

dxf.Entities.Add(insert);

dxf.Save("insert.dxf");
dxf = DxfDocument.Load("insert.dxf");
