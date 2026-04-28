using netDxf;
using netDxf.Entities;
using netDxf.Tables;

double offset = 4;

Layer layer = new("Layer1") { Color = AciColor.Blue };
Vector2 start1 = new(-2, 2);
Vector2 end1 = new(2, -2);
Vector2 start2 = new(-1, -3);
Vector2 end2 = new(1, 3);

Vector2 p1 = new(2, 0);
Vector2 p2 = new(0, 2);
Vector2 p3 = new(-2, 0);
Vector2 p4 = new(0, -2);

Line line1 = new(start1, end1) { Layer = layer };
Line line2 = new(start2, end2) { Layer = layer };

Angular2LineDimension dim1 = new(line2, line1, offset);
dim1.SetDimensionLinePosition(p1);

Angular2LineDimension dim2 = new(line2, line1, offset);
dim2.SetDimensionLinePosition(p2);

Angular2LineDimension dim3 = new(line1, line2, offset);
dim3.SetDimensionLinePosition(p3);

Angular2LineDimension dim4 = new(line1, line2, offset);
dim4.SetDimensionLinePosition(p4);

DxfDocument dxf = new()
{
    BuildDimensionBlocks = true
};
dxf.Entities.Add(line1);
dxf.Entities.Add(line2);
dxf.Entities.Add(dim1);
dxf.Entities.Add(dim2);
dxf.Entities.Add(dim3);
dxf.Entities.Add(dim4);
dxf.Save("test.dxf");

//dxf = DxfDocument.Load("test1.dxf");
//foreach (var d in dxf.Dimensions)
//    d.Update();
//dxf.Entities.Add((EntityObject) dim1.Clone());
//dxf.Entities.Add((EntityObject) dim2.Clone());
//dxf.Entities.Add((EntityObject) dim3.Clone());
//dxf.Entities.Add((EntityObject) dim4.Clone());
//dxf.Save("test2.dxf");
