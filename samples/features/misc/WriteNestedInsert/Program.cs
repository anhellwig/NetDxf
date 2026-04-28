using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

// nested blocks
DxfDocument dxf = new();

Block nestedBlock = new("Nested block");
Circle circle = new(Vector3.Zero, 5)
{
    Layer = new Layer("circle")
};
circle.Layer.Color.Index = 2;
nestedBlock.Entities.Add(circle);

AttributeDefinition attdef = new("NewAttribute")
{
    Prompt = "InfoText",
    Alignment = TextAlignment.MiddleCenter
};
nestedBlock.AttributeDefinitions.Add(attdef);

Insert nestedInsert = new(nestedBlock, new Vector3(0, 0, 0)); // the position will be relative to the position of the insert that nest it
nestedInsert.Attributes[0].Value = 24.ToString();

Insert nestedInsert2 = new(nestedBlock, new Vector3(-20, 0, 0)); // the position will be relative to the position of the insert that nest it
nestedInsert2.Attributes[0].Value = (-20).ToString();

Block block = new("MyBlock");
block.Entities.Add(new Line(new Vector3(-5, -5, 0), new Vector3(5, 5, 0)));
block.Entities.Add(new Line(new Vector3(5, -5, 0), new Vector3(-5, 5, 0)));
block.Entities.Add(nestedInsert);
block.Entities.Add(nestedInsert2);

Insert insert = new(block, new Vector3(5, 5, 5))
{
    Layer = new Layer("insert")
};

dxf.Entities.Add(insert);
//dxf.Entities.Add(circle); // this is not allowed the circle is already part of a block

dxf.Save("nested insert.dxf");
dxf = DxfDocument.Load("nested insert.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("nested insert copy.dxf");
