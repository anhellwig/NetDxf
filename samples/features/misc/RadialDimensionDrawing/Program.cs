using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Vector3 center = new(1, 2, 0);
double radius = 2.42548;
Circle circle = new(center, radius)
{
    Normal = new Vector3(1, 1, 1)
};
DimensionStyle myStyle = new("MyStyle")
{
    DimSuffix = "mm",
    LengthPrecision = 2,
    DecimalSeparator = ','
};

RadialDimension dim = new(circle, 30.0, myStyle);
dxf.Entities.Add(circle);
dxf.Entities.Add(dim);
dxf.Save("radial dimension.dxf");

dxf = DxfDocument.Load("radial dimension.dxf");
