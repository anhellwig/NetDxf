using netDxf;
using netDxf.Blocks;
using netDxf.Collections;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Tables;

Layer layer = new("Layer1") { Color = AciColor.Green };
Line line1 = new(new Vector2(0, 0), new Vector2(50, 50)) { Layer = layer };
Line line2 = new(new Vector2(0, 0), new Vector2(50, -50)) { Layer = layer };
Line line3 = new(new Vector2(0, 0), new Vector2(-50, -50)) { Layer = layer };

DxfDocument doc = new();

// this specifies the layout where the entities will be added when using the Entities.Add() method of the DxfDocument (by default is the "Model" layout)
doc.Entities.ActiveLayout = Layout.ModelSpaceName;
// this was the only way to add entities to the document
doc.Entities.Add(line1);

// internally in the DXF all entities belongs to a block one way or the other,
// an entity might be part of a block created by the user,
// or one of the internal block created to represent the Model Space or the multiple Paper Spaces that may appear

// now you can add entities directly through the model space block
doc.Blocks[Block.DefaultModelSpaceName].Entities.Add(line2);

// this is also valid, accessing the model space block through the layout
doc.Layouts[Layout.ModelSpaceName].AssociatedBlock.Entities.Add(line3);

// either way will end up with the same result
doc.Save("test.dxf");


// making a copy of the model space block, you must manually give a valid name, otherwise an ArgumentException will be risen
Block cloned = (Block)doc.Blocks[Block.DefaultModelSpaceName].Clone("FullCopy");
DxfDocument copy = new();
Insert ins = new(cloned);
copy.Entities.Add(ins);
copy.Save("clone.dxf");

// something similar can be done when reading entities from a document
DxfDocument loaded = DxfDocument.Load("test.dxf");

// this two list will return the same entities, this is how to access the full list of entities that belongs to a layout
EntityCollection entities1 = loaded.Layouts[Layout.ModelSpaceName].AssociatedBlock.Entities;
EntityCollection entities2 = loaded.Blocks[Block.DefaultModelSpaceName].Entities;

// this will iterate through the lines we previously added to the doc DxfDocument (using Linq)
foreach (Line line in entities1.OfType<Line>())
{
    line.Color = AciColor.Blue;
}

// this specifies the active layout from where we will pick up the entities
// when using the properties Lines, Circles, Arcs,... of the DxfDocument (by default is the "Model" layout)
doc.Entities.ActiveLayout = Layout.ModelSpaceName;
// accessing the list of entities through the properties Lines, Circles, Arcs,... of the DxfDocument
// will return the list of entities of that specific type contained in the active layout
foreach (Line line in loaded.Entities.Lines)
{
    line.Color = AciColor.Blue;
}

// both ways will end up with the same result
loaded.Save("test compare 1.dxf");


// Something similar can be done when removing entities from a document
// pick up the first entity of the list, we now in advance it will be a line (in reality it might contain any kind of entity)
Line delete = (Line)loaded.Blocks[Block.DefaultModelSpaceName].Entities[0];

bool isDeleted;
// this was the way of removing entities from the document ( isDeleted = true)
isDeleted = loaded.Entities.Remove(delete);

// but now we can do the same directly through the block,
// this way we need to specify the layout, we might know it in advance, like now we are always working in the model layout
isDeleted = loaded.Layouts[Layout.ModelSpaceName].AssociatedBlock.Entities.Remove(delete); // (isDeleted = false)
isDeleted = loaded.Blocks[Block.DefaultModelSpaceName].Entities.Remove(delete); // (isDeleted = false)

// or we can access the owner of the line 
// pick up another line from the document, the old one has now owner anymore
delete = (Line)loaded.Blocks[Block.DefaultModelSpaceName].Entities[0];
isDeleted = loaded.Blocks[delete.Owner.Name].Entities.Remove(delete); // (isDeleted = true)

// only one more line remains in the document
loaded.Save("test compare 2.dxf");
