using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Vector3 center = new(1, 2, 0);
double radius = 2.42548;
Circle circle = new(center, radius);
//circle.Normal = new Vector3(1, 1, 1);
DimensionStyle myStyle = new("MyStyle")
{
    DimSuffix = "mm",
    LengthPrecision = 2,
    DecimalSeparator = ','
};

DiametricDimension dim = new(circle, 30.0, myStyle);
dxf.Entities.Add(circle);
dxf.Entities.Add(dim);
dxf.Save("diametric dimension.dxf");

dxf.Entities.Remove(dim);
dxf.Save("diametric dimension removed.dxf");

dxf = DxfDocument.Load("diametric dimension.dxf");
// remove entity with a handle
Dimension dimLoaded = (Dimension)dxf.GetObjectByHandle(dim.Handle);
dxf.Entities.Remove(dimLoaded);
dxf.Save("diametric dimension removed 2.dxf");
