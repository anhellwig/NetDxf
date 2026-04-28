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
LinearDimension dimX1 = new(line1, offset, 0, Vector3.UnitZ, myStyle);
LinearDimension dimY1 = new(line1, offset, 90, Vector3.UnitZ, myStyle);
LinearDimension dim5 = new(line1, offset, -30, Vector3.UnitZ, myStyle);
LinearDimension dim6 = new(line1, offset, -60, Vector3.UnitZ, myStyle);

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
LinearDimension dimX2 = new(line2, offset, -30.0, Vector3.UnitZ, myStyle);
LinearDimension dimY2 = new(line2, offset, -60.0, Vector3.UnitZ, myStyle);
LinearDimension dim3 = new(line2, offset, 30.0, Vector3.UnitZ, myStyle);
LinearDimension dim4 = new(line2, offset, 60.0, Vector3.UnitZ, myStyle);

dxf.Entities.Add(dimX1);
dxf.Entities.Add(dimY1);
dxf.Entities.Add(dimX2);
dxf.Entities.Add(dimY2);
dxf.Entities.Add(dim3);
dxf.Entities.Add(dim4);
dxf.Entities.Add(dim5);
dxf.Entities.Add(dim6);
dxf.Save("dimension drawing.dxf");
