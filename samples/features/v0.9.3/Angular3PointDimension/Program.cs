using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using netDxf.Units;

DxfDocument dxf = new();

DimensionStyle myStyle = new("MyStyle")
{
    DimLineExtend = 0.18,
    LengthPrecision = 2,
    DimScaleOverall = 2.0,
    DimLineColor = AciColor.Yellow,
    DimArrow1 = DimensionArrowhead.Box,
    DimArrow2 = DimensionArrowhead.DotBlank,
    TextColor = AciColor.Red,
    AngularPrecision = 4,
    DimAngularUnits = AngleUnitType.DegreesMinutesSeconds
};

Vector3 center = new(1, 2, 0);
double radius = 2.5;
Arc arc = new(center, radius, -32.8, 160.5);
Angular3PointDimension dim1 = new(arc, 5, myStyle);
Angular3PointDimension dim2 = new(arc, -5, myStyle);
dxf.Entities.Add(arc);
dxf.Entities.Add(dim1);
dxf.Entities.Add(dim2);
dxf.Save("dimension drawing.dxf");

dxf = DxfDocument.Load("dimension drawing.dxf");

DxfDocument doc = new();
foreach (var c in dxf.Entities.Circles)
{
    doc.Entities.Add((EntityObject)c.Clone());
}
foreach (var d in dxf.Entities.Dimensions)
{
    doc.Entities.Add((EntityObject)d.Clone());
}

doc.Save("dimension drawing saved.dxf");
