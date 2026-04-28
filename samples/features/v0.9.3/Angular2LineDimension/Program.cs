using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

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

double offset = 4;

Layer layer = new("Layer1") { Color = AciColor.Blue };
Vector2 s1 = new(-2, 2);
Vector2 s2 = new(2, -2);

Vector2 e1 = new(-1, -3);
Vector2 e2 = new(1, 3);

Line line1 = new(s1, s2) { Layer = layer };
Line line2 = new(e1, e2) { Layer = layer };
Angular2LineDimension dim1 = new(line1, line2, offset, myStyle);
Angular2LineDimension dim2 = new(line1, line2, -offset, myStyle);
line1.Reverse();
Angular2LineDimension dim3 = new(line2, line1, offset, myStyle);
Angular2LineDimension dim4 = new(line2, line1, -offset, myStyle);

DxfDocument dxf = new();
dxf.Entities.Add(line1);
dxf.Entities.Add(line2);
dxf.Entities.Add(dim1);
//dxf.Entities.Add(dim2);
//dxf.Entities.Add(dim3);
//dxf.Entities.Add(dim4);
dxf.Save("dimension drawing.dxf");
dxf = DxfDocument.Load("dimension drawing.dxf");
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
dxf.Save("dimension drawing saved.dxf");
