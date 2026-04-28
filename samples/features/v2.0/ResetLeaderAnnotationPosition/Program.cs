using netDxf;
using netDxf.Entities;
using netDxf.Tables;

List<Vector2> vertexes1 =
[
    new Vector2(0, 0), new Vector2(5, 5)
];

Leader leader1 = new("Sample annotation", vertexes1);
//leader1.Normal = new Vector3(1);
//leader1.Update(false);

Leader leader2 = (Leader)leader1.Clone();
//leader2.Normal = new Vector3(1,1,0);
// a text annotation with style
DimensionStyle style = new("MyStyle")
{
    DimLineColor = AciColor.Green,
    TextColor = AciColor.Blue,
    LeaderArrow = DimensionArrowhead.DotBlank,
    DimScaleOverall = 2.0
};
leader2.Style = style;
// We need to call manually the method Update if the annotation position is modified,
// or the Leader properties like Style, Normal, Elevation, Annotation, TextVerticalPosition, and/or Offset.
// normally the leader hook (last leader vertex) is modified according to the position of the annotation.
((MText)leader2.Annotation).Position = new Vector3(5, 10, 0);
//((MText)leader2.Annotation).Position = MathHelper.Transform(new Vector3(5, 10, 0), leader2.Normal, CoordinateSystem.Object, CoordinateSystem.World);
leader2.Update(false);

Leader leader3 = (Leader)leader1.Clone();
leader3.Hook = new Vector2(-5, 5);
// if we need to move the annotation position according to the leader hook (last leader vertex),
// we will set the Update argument to true, otherwise the leader hook will be modified according to the annotation position
leader3.Update(true);

DxfDocument doc = new();
doc.Entities.Add(leader1);
doc.Entities.Add(leader2);
doc.Entities.Add(leader3);
doc.Save("test.dxf");

DxfDocument dxf = DxfDocument.Load("test.dxf");
dxf.Save("test compare.dxf");
