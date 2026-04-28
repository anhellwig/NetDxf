using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

Layer layer1 = new("layer1") { Color = AciColor.Blue };
Layer layer2 = new("layer2") { Color = AciColor.Green };

Line line = new(new Vector2(0, 0), new Vector2(10, 10))
{
    Layer = layer1
};
Circle circle = new(new Vector2(0, 0), 10)
{
    Layer = layer2
};

double offset = -0.9;
Vector2 p1 = new(1, 2);
Vector2 p2 = new(2, 6);

DimensionStyle myStyle = new("MyDimStyle")
{
    DimSuffix = "mm"
};
AlignedDimension dim1 = new(p1, p2, offset, myStyle);

//text
TextStyle style = new("MyTextStyle", "Arial.ttf");
Text text = new("Hello world!", Vector3.Zero, 10.0f, style)
{
    Layer = new Layer("text")
    {
        Color = { Index = 8 }
    },
    Alignment = TextAlignment.TopRight
};

HeaderVariables variables = new()
{
    AcadVer = DxfVersion.AutoCad2004
};
DxfDocument dxf = new();
dxf.Entities.Add([line, circle, dim1, text]);
dxf.Save("before remove.dxf");

dxf.Entities.Remove(circle);
dxf.Save("after remove.dxf");

dxf.Entities.Add(circle);
dxf.Save("after remove and add.dxf");

dxf.Entities.Remove(dim1);
dxf.Save("remove dim.dxf");

dxf.Entities.Add(dim1);
dxf.Save("add dim.dxf");

DxfDocument dxf2 = DxfDocument.Load("dim block names.dxf");
dxf2.Entities.Add(dim1);
dxf2.Save("dim block names2.dxf");
