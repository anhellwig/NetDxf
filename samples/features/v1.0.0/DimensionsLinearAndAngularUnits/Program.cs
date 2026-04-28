using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using netDxf.Units;

DimensionStyle style = new("MyStyle")
{
    // DIMDEC defines the number of decimal places.
    // For Architectural and Fractional units the minimum fraction is defined by 1/2^DIMDEC.
    LengthPrecision = 4,
    FractionType = FractionFormatType.Horizontal,
    DimLengthUnits = LinearUnitType.Engineering,
    SuppressLinearTrailingZeros = true,
    SuppressZeroFeet = false,
    SuppressZeroInches = false,
    DimScaleLinear = 10.0,
    // the round off to nearest DIMRND is applied to the linear dimension measurement after applying the scale DIMLFAC
    DimRoundoff = 0.025,
    AngularPrecision = 2,
    DimAngularUnits = AngleUnitType.DegreesMinutesSeconds
};

Layer layer = new("Layer1") { Color = AciColor.Blue };

Vector2 p1 = new(0, 0);
Vector2 p2 = new(21.2548, 02);

LinearDimension dim = new(p1, p2, 4, 0, style);

Vector2 s1 = new(-2, 2);
Vector2 s2 = new(2, -2);

Vector2 e1 = new(-1, -3);
Vector2 e2 = new(1, 3);

Line line1 = new(s1, s2) { Layer = layer };
Line line2 = new(e1, e2) { Layer = layer };
Angular2LineDimension dim1 = new(line2, line1, 4, style);

DxfDocument doc = new();
doc.Entities.Add(dim);
doc.Entities.Add(dim1);
doc.Save("DimensionsLinearAndAngularUnits.dxf");

DxfDocument dxf = DxfDocument.Load("DimensionsLinearAndAngularUnits.dxf");
