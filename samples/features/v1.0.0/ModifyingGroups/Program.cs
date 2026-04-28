using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Objects;

Line line1 = new(new Vector2(0, 0), new Vector2(100, 100))
{
    Color = AciColor.Red
};
Line line2 = new(new Vector2(100, 0), new Vector2(200, 100))
{
    Color = AciColor.Yellow
};
Line line3 = new(new Vector2(200, 0), new Vector2(300, 100))
{
    Color = AciColor.Magenta
};

DxfDocument doc = new();

Block blk = new("MyBlock");
blk.Entities.Add(line1);
Insert ins = new(blk);
doc.Entities.Add(ins);

doc.Entities.Add(line2);

Layout layout = new("Layout1");
doc.Layouts.Add(layout);
doc.Entities.ActiveLayout = layout.Name;
doc.Entities.Add(line3);

// group
Group group = new("MyGroup");
doc.Groups.Add(group);

// the Add method will also add the entities contained in a group to the document (in the active layout).
doc.Groups.Add(group);

// when the group belongs to a document, all entities must belong to the same document.
// even if it does not sound very useful, a group can contain entities that belongs to different layouts and even blocks.
group.Entities.Add(line1);
group.Entities.Add(line2);
group.Entities.Add(line3);

Line line4 = new(new Vector2(300, 0), new Vector2(400, 100))
{
    Color = AciColor.Blue
};
// if a new entity, that does not belong to any document, is added to the group, it will be added to the group document active layout.
doc.Entities.ActiveLayout = Layout.ModelSpaceName;
group.Entities.Add(line4);

Line line5 = new(new Vector2(400, 0), new Vector2(500, 100))
{
    Color = AciColor.Green
};
DxfDocument doc2 = new();
doc2.Entities.Add(line5);

// this is illegal, line5 belongs to another document.
//group.Entities.Add(line5);
// you need to clone the entity before adding it to the group. This is also the common practice to copy entities between documents.
group.Entities.Add((EntityObject)line5.Clone());

// remember removing a group only deletes it from the collection not the entities
//doc.Groups.Remove(group);
doc.Save("group.dxf");

doc = DxfDocument.Load("group.dxf");
