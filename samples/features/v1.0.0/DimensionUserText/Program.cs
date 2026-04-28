using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

DxfDocument dxf = new(DxfVersion.AutoCad2010);

Vector3 p2 = new(0, 0, 0);
Vector3 p1 = new(5, 0, 0);

Line line1 = new(p1, p2)
{
    Layer = new Layer("Reference line")
    {
        Color = AciColor.Green
    }
};
dxf.Entities.Add(line1);

DimensionStyle style = new("MyStyle");

double offset = 0.75;
LinearDimension dim = new(line1, offset, 0, Vector3.UnitZ, style)
{
    UserText = null // 5.00 (this is the default behavior)
};
dxf.Entities.Add(dim);

dim = new LinearDimension(line1, 2 * offset, 0, Vector3.UnitZ, style)
{
    UserText = string.Empty // 5.00 (same behavior as null)
};
dxf.Entities.Add(dim);

dim = new LinearDimension(line1, 3 * offset, 0, Vector3.UnitZ, style)
{
    UserText = " " // No dimension text will be drawn (one blank space)
};
dxf.Entities.Add(dim);

dim = new LinearDimension(line1, 4 * offset, 0, Vector3.UnitZ, style)
{
    UserText = "<>" // 5.00 (the characters <> will be substituted with the style.DIMPOST property)
};
dxf.Entities.Add(dim);

dim = new LinearDimension(line1, 5 * offset, 0, Vector3.UnitZ, style)
{
    UserText = "Length: <> mm" // Length: 5.00 mm (the characters <> will be substituted with the style.DIMPOST property)
};
dxf.Entities.Add(dim);

dim = new LinearDimension(line1, 6 * offset, 0, Vector3.UnitZ, style)
{
    UserText = "User text" // User text
};
dxf.Entities.Add(dim);

dxf.Save("DimensionUserText.dxf");
