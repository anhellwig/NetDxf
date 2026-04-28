using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;

// a text annotation with style
DimensionStyle style = new("MyStyle")
{
    DimLineColor = AciColor.Green,
    TextColor = AciColor.Blue,
    //LeaderArrow = DimensionArrowhead.DotBlank,
    DimScaleOverall = 2.0
};

// a basic text annotation
List<Vector2> vertexes1 = [new Vector2(0, 0), new Vector2(7, 7)];
//Leader leader1 = new Leader("Sample annotation", vertexes1, style);


Leader leader1 = new(vertexes1, style)
{
    Annotation = new MText("Sample annotation"),
    HasHookline = true
};
leader1.Update(true);
//leader1.Annotation = new Text("Sample annotation", style.TextHeight);

//// a tolerance annotation
//List<Vector2> vertexes3 = new List<Vector2>();
//vertexes3.Add(new Vector2(0));
//vertexes3.Add(new Vector2(5, 5));
//vertexes3.Add(new Vector2(7.5, 5));
//ToleranceEntry entry = new ToleranceEntry
//{
//    GeometricSymbol = ToleranceGeometricSymbol.Symmetry,
//    Tolerance1 = new ToleranceValue(true, "12.5", ToleranceMaterialCondition.Maximum)
//};
//Leader leader1 = new Leader(entry, vertexes3);
//((Tolerance) leader1.Annotation).TextHeight = 0.35;

// a block annotation
Block block = new("BlockAnnotation");
block.Entities.Add(new Line(new Vector2(-1, -1), new Vector2(1, 1)));
block.Entities.Add(new Line(new Vector2(-1, 1), new Vector2(1, -1)));
block.Entities.Add(new Circle(Vector2.Zero, 0.5));

Insert ins = new(block);

//List<Vector2> vertexes4 = new List<Vector2>();
//vertexes4.Add(new Vector2(0));
//vertexes4.Add(new Vector2(-5, -5));
//vertexes4.Add(new Vector2(-7.5, -5));
//Leader leader1 = new Leader(block, vertexes4);

// add entities to the document
DxfDocument doc = new();
//doc.Entities.Add((EntityObject) leader1.Clone());
doc.Entities.Add(leader1);


Leader leader2 = (Leader)leader1.Clone();
//Matrix3 trans = Matrix3.Scale(2);
Matrix3 trans = Matrix3.Identity;
trans[1, 1] *= -1;
//Matrix3 trans = Matrix3.RotationZ(210 * MathHelper.DegToRad);
leader2.TransformBy(trans, Vector3.Zero);
//leader2.TransformBy(trans, new Vector3(0, -10, 0));
doc.Entities.Add(leader2);


//leader1.Annotation = ins;

//leader2.Annotation = null;

doc.Entities.Remove(leader1);

doc.Save("test.dxf");
