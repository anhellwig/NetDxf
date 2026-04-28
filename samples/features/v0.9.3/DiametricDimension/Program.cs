using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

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

Vector3 center = new(1, 2, 0);
double radius = 3;
Circle circle = new(center, radius);
//circle.Normal = new Vector3(1, 1, 1);
double angle = MathHelper.HalfPI * 0.5;
Vector3 refPoint = center + new Vector3(radius * Math.Cos(angle), radius * Math.Cos(angle), 0);

//DiametricDimension dim = new DiametricDimension(center, refPoint, -1.0, myStyle);
DiametricDimension dim1 = new(circle, 0, myStyle);
DiametricDimension dim2 = new(circle, 45, myStyle);
DiametricDimension dim3 = new(circle, 90, myStyle);
DiametricDimension dim4 = new(circle, 120, myStyle);
DiametricDimension dim5 = new(circle, 180, myStyle);
DiametricDimension dim6 = new(circle, 220, myStyle);
DiametricDimension dim7 = new(circle, 270, myStyle);
DiametricDimension dim8 = new(circle, 330, myStyle);

// if the dimension normal is not equal to the circle normal strange things might happen at the moment
//dim1.Normal = circle.Normal;
dxf.Entities.Add(circle);
dxf.Entities.Add(dim1);
dxf.Entities.Add(dim2);
dxf.Entities.Add(dim3);
dxf.Entities.Add(dim4);
dxf.Entities.Add(dim5);
dxf.Entities.Add(dim6);
dxf.Entities.Add(dim7);
dxf.Entities.Add(dim8);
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
