using netDxf;
using netDxf.Entities;
using netDxf.Objects;

Line line1 = new(new Vector2(0, 0), new Vector2(100, 100));
Line line2 = new(new Vector2(100, 0), new Vector2(200, 100));
Line line3 = new(new Vector2(200, 0), new Vector2(300, 100));

// named group
Group group1 = new("MyGroup", [line1, line2]);

//unnamed group
Group group2 = new([line1, line3]);

DxfDocument dxf = new();
// the AddGroup method will also add the entities contained in a group to the document.
dxf.Groups.Add(group1);
dxf.Groups.Add(group2);

List<DxfObjectReference> list = dxf.Groups.GetReferences(group1);
dxf.Save("group.dxf");

dxf = DxfDocument.Load("group.dxf");

group1 = dxf.Groups[group1.Name];
group2 = dxf.Groups[group2.Name];
dxf.Groups.Remove(group1);
dxf.Groups.Remove(group2);
dxf.Save("group copy.dxf");
