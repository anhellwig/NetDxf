using netDxf;
using netDxf.Entities;
using netDxf.Objects;

Line line1 = new(Vector2.Zero, Vector2.UnitX);
Line line2 = new(Vector2.Zero, Vector2.UnitY);
Group group = new();
group.Entities.Add(line1);
group.Entities.Add(line2);

DxfDocument dxf = new();
// when we add a group to the document all the entities contained in the group will be automatically added to the document
dxf.Groups.Add(group);

// adding the group entities to the document will raise an exception since they are already added to the document
//dxf.Entities.Add(line1);
//dxf.Entities.Add(line2);

dxf.Save("group.dxf");

DxfDocument load = DxfDocument.Load("group.dxf");
