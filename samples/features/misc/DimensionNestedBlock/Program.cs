
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Vector3 p1 = new(0, 0, 0);
Vector3 p2 = new(5, 5, 0);
Line line = new(p1, p2);

DimensionStyle myStyle = new("MyStyle")
{
    DimSuffix = "mm",
    LengthPrecision = 2
};
LinearDimension dim = new(line, 7, 0.0, Vector3.UnitZ, myStyle);

Block nestedBlock = new("NestedBlock");
nestedBlock.Entities.Add(line);
Insert nestedIns = new(nestedBlock);

Block block = new("MyBlock");
block.Entities.Add(dim);
block.Entities.Add(nestedIns);

Insert ins = new(block)
{
    Position = new Vector3(10, 10, 0)
};
dxf.Entities.Add(ins);

Circle circle = new(p2, 5);
Block block2 = new("MyBlock2");
block2.Entities.Add(circle);

Insert ins2 = new(block2)
{
    Position = new Vector3(-10, -10, 0)
};
dxf.Entities.Add(ins2);

Block block3 = new("MyBlock3");
block3.Entities.Add((EntityObject)ins.Clone());
block3.Entities.Add((EntityObject)ins2.Clone());

Insert ins3 = new(block3)
{
    Position = new Vector3(-10, 10, 0)
};
dxf.Entities.Add(ins3);

dxf.Save("nested blocks.dxf");

dxf = DxfDocument.Load("nested blocks.dxf");

dxf.Save("nested blocks.dxf");
