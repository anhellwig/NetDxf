// a basic text annotation
using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;

List<Vector2> vertexes1 = [new Vector2(0, 0), new Vector2(-5, 5)];
Leader leader1 = new("Sample annotation", vertexes1);
//leader1.TextVerticalPosition = LeaderTextVerticalPosition.Above;
//((MText) leader1.Annotation).Position = new Vector3(5, 5, 0);
leader1.Update(false);

//leader1.TextVerticalPosition = LeaderTextVerticalPosition.Centered;
//leader1.Offset = new Vector2(0, -0.5);
// We need to call manually the method Update if the annotation position is modified,
// or the Leader properties like Style, Normal, Elevation, Annotation, TextVerticalPosition, and/or Offset.
//leader1.Update(true);


//DxfDocument compare = DxfDocument.Load("Leader compare.dxf");
//Leader l = compare.Entities.Leaders.ElementAt(0);

// leader not in the XY plane
Leader cloned = (Leader)leader1.Clone();
cloned.Normal = new Vector3(1);
cloned.Elevation = 5;
cloned.Update(true);

// a text annotation with style
DimensionStyle style = new("MyStyle")
{
    DimLineColor = AciColor.Green,
    TextColor = AciColor.Blue,
    LeaderArrow = DimensionArrowhead.DotBlank,
    DimScaleOverall = 2.0
};

List<Vector2> vertexes2 = [new Vector2(0, 0), new Vector2(-5, -5)];
Leader leader2 = new("Sample annotation", vertexes2, style);
((MText)leader2.Annotation).AttachmentPoint = MTextAttachmentPoint.MiddleLeft;
leader2.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.TextVerticalPlacement, DimensionStyleTextVerticalPlacement.Centered));
leader2.Normal = new Vector3(1);
leader2.Elevation = 5;
leader2.Update(true);

// a tolerance annotation,
// its hook point will always appear at the left since I have no way of measuring the real length of a tolerance,
// and it has no alignment options as the MText does.
List<Vector2> vertexes3 = [new Vector2(0), new Vector2(5, -5), new Vector2(7.5, -5)];
ToleranceEntry entry = new()
{
    GeometricSymbol = ToleranceGeometricSymbol.Symmetry,
    Tolerance1 = new ToleranceValue(true, "12.5", ToleranceMaterialCondition.Maximum)
};
Leader leader3 = new(entry, vertexes3);

// a block annotation
Block block = new("BlockAnnotation");
block.Entities.Add(new Line(new Vector2(-1, -1), new Vector2(1, 1)));
block.Entities.Add(new Line(new Vector2(-1, 1), new Vector2(1, -1)));
block.Entities.Add(new Circle(Vector2.Zero, 0.5));

List<Vector2> vertexes4 = [new Vector2(0), new Vector2(-5, -5), new Vector2(-7.5, -5)];
Leader leader4 = new(block, vertexes4);
// change the leader offset to move the leader hook (the last vertex of the leader vertexes list) in relation to the annotation position.
//leader4.Offset = new Vector2(1, 1);
leader4.Update(true);

// add entities to the document
DxfDocument doc = new();
//doc.Entities.Add(cloned);
//doc.Entities.Add(leader1);
//doc.Entities.Add(leader2);
//doc.Entities.Add(leader3);
doc.Entities.Add(leader4);
doc.Save("Leader.dxf");

DxfDocument test = DxfDocument.Load("Leader.dxf");
test.Save("test.dxf");
