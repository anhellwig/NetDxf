using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Units;

DxfDocument doc = new();
doc.DrawingVariables.InsUnits = DrawingUnits.Centimeters;
Line existingLine = new(new Vector2(-10, 10), new Vector2(10, -10));
doc.Entities.Add(existingLine);

AttributeDefinition attDef4 = new("MyAttribute4")
{
    Value = "MyValue4",
    Alignment = TextAlignment.TopCenter
};
Block block = new("MyBlock", null, new List<AttributeDefinition> { attDef4 });
block.Record.Units = DrawingUnits.Millimeters;

// this is incorrect we cannot add an entity that belongs to a document when the block does not belong to anyone.
//block.Entities.Add(existingLine);
doc.Blocks.Add(block);
// you cannot add an entity that belongs to a different document or block. Clone it instead or removed first from its previous owner.

existingLine.Owner.Entities.Remove(existingLine);
block.Entities.Add(existingLine);

// now we can modify the block properties even if it has been already added to the document
Line line = new(new Vector2(-10, -10), new Vector2(10, 10));

// when new entities that do not belong to anyone are added to an existing block, they will also be added to the document
block.Entities.Add(line);

DxfDocument doc2 = new();
Circle circle = new(Vector2.Zero, 5);
doc2.Entities.Add(circle);

// this is incorrect the circle already belongs to another document
//block.Entities.Add(circle);
// we need to clone it first
Circle circle2 = (Circle)circle.Clone();
circle2.Radius = 2.5;
block.Entities.Add(circle2);

//you could also remove circle2 from doc2 and add it to the block
doc2.Entities.Remove(circle);
block.Entities.Add(circle);

AttributeDefinition attDef = new("MyAttribute1")
{
    Value = "MyValue1"
};
block.AttributeDefinitions.Add(attDef);

// the same that is applicable to entities is also true to attribute definitions
AttributeDefinition attDef2 = new("MyAttribute2")
{
    Value = "MyValue2",
    Alignment = TextAlignment.BaselineRight
};
block.AttributeDefinitions.Add(attDef2);

Insert ins = new(block);
doc.Entities.Add(ins);

// if the insert has been added to a document, any new attribute definitions added to the block will not be reflected in the insert
// this mimics the behavior in AutoCad
AttributeDefinition attDef3 = new("MyAttribute3")
{
    Value = "MyValue3",
    Alignment = TextAlignment.TopCenter
};
block.AttributeDefinitions.Add(attDef3);
ins.Rotation = 30;

// to update the insert attributes call the method Sync, this method will also call the method TransformAttributes
ins.Sync();

// the ins2 will have all three attributes
Insert ins2 = new(block, new Vector2(20, 0));
doc.Entities.Add(ins2);

doc.Save("Test.dxf");

block.Name = "MyBlockRenamed";

doc.Save("BlockRename.dxf");
