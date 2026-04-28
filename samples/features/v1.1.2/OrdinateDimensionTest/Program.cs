using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new()
{
    BuildDimensionBlocks = true
};

Vector2 origin = new(2, 1);
Vector2 refX = new(1, 0);
Vector2 refY = new(0, 2);
double length = 3;
double angle = 30;

DimensionStyle myStyle = new("MyStyle")
{
    DimLineExtend = 0.18,
    LengthPrecision = 2,
    DimScaleOverall = 2.0,
    DimLineColor = AciColor.Yellow,
    DimArrow1 = DimensionArrowhead.Box,
    DimArrow2 = DimensionArrowhead.DotBlank,
    TextColor = AciColor.Red
};

OrdinateDimension dimX1 = new(origin, origin + refX, length, OrdinateDimensionAxis.X, 0, myStyle);
OrdinateDimension dimX2 = new(origin, origin + refX, length, OrdinateDimensionAxis.X, angle, myStyle);
OrdinateDimension dimY1 = new(origin, origin + refY, length, OrdinateDimensionAxis.Y, 0, myStyle);
OrdinateDimension dimY2 = new(origin, origin + refY, length, OrdinateDimensionAxis.Y, angle, myStyle);

//dxf.Entities.Add(dimX1);
dxf.Entities.Add(dimX2);
//dxf.Entities.Add(dimY1);
dxf.Entities.Add(dimY2);

Line lineX = new(origin, origin + 5 * Vector2.UnitX);
Line lineY = new(origin, origin + 5 * Vector2.UnitY);

Vector2 point = Vector2.Polar(new Vector2(origin.X, origin.Y), 5, angle * MathHelper.DegToRad);
Line lineXRotate = new(origin, new Vector2(point.X, point.Y));

point = Vector2.Polar(new Vector2(origin.X, origin.Y), 5, angle * MathHelper.DegToRad + MathHelper.HalfPI);
Line lineYRotate = new(origin, new Vector2(point.X, point.Y));

//dxf.Entities.Add(lineX);
//dxf.Entities.Add(lineY);
dxf.Entities.Add(lineXRotate);
dxf.Entities.Add(lineYRotate);

dxf.Save("test1.dxf");

dxf = DxfDocument.Load("test1.dxf");
//foreach (var d in dxf.Dimensions)
//{
//    d.Update();
//}
//dxf.Entities.Add((EntityObject) dimX1.Clone());
//dxf.Entities.Add((EntityObject)dimX2.Clone());
//dxf.Entities.Add((EntityObject)dimY1.Clone());
//dxf.Entities.Add((EntityObject)dimY2.Clone());

dxf.Save("test2.dxf");
