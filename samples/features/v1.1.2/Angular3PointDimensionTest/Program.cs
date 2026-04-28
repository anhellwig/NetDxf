using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new()
{
    BuildDimensionBlocks = true
};
Vector2 center = new(0, 0);
Vector2 start = new(7, 1);
Vector2 end = new(1, 7);
Angular3PointDimension dim1 = new(center, start, end, 8);
//dim1.SetDimensionLinePosition(new Vector2(2, 2));
//dim1.SetDimensionLinePosition(new Vector2(-2, 0));

Arc arc = new(center, 2, Vector2.Angle(start) * MathHelper.RadToDeg, Vector2.Angle(end) * MathHelper.RadToDeg)
{
    Layer = new Layer("Layer1") { Color = AciColor.Blue }
};

Angular3PointDimension dim2 = new(arc, 4);
dxf.Entities.Add(arc);
dxf.Entities.Add(dim1);
//dxf.Entities.Add(dim2);
dxf.Save("test1.dxf");

//dxf = DxfDocument.Load("test1.dxf");

//foreach (var d in dxf.Dimensions)
//    d.Update();

//dxf.Entities.Add((EntityObject) dim1.Clone());
//dxf.Entities.Add((EntityObject) dim2.Clone());
//dxf.Save("test2.dxf");
