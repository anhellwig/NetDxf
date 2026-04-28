using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

DxfDocument dxf = new(DxfVersion.AutoCad2010)
{
    BuildDimensionBlocks = true
};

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

Vector3 p1 = new(0, -5, 0);
Vector3 p2 = new(-5, 0, 0);

Line line1 = new(p1, p2)
{
    Layer = new Layer("Reference line")
    {
        Color = AciColor.Green
    }
};
dxf.Entities.Add(line1);

double offset = 4;
AlignedDimension dim1 = new(line1, offset, Vector3.UnitZ, myStyle);
AlignedDimension dim11 = new(line1, -offset, Vector3.UnitZ, myStyle);

Vector3 p3 = new(6, -5, 0);
Vector3 p4 = new(11, 0, 0);
Line line2 = new(p3, p4)
{
    Layer = new Layer("Reference line")
    {
        Color = AciColor.Green
    }
};
dxf.Entities.Add(line2);
AlignedDimension dim2 = new(line2, offset, Vector3.UnitZ, myStyle);
AlignedDimension dim21 = new(line2, -offset, Vector3.UnitZ, myStyle);

dxf.Entities.Add(dim1);
dxf.Entities.Add(dim11);
dxf.Entities.Add(dim2);
dxf.Entities.Add(dim21);

dxf.Save("dimension drawing.dxf");
