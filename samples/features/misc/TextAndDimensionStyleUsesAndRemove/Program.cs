using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Tables;

DxfDocument dxf = new();

Layer layer1 = new("Layer1")
{
    Color = AciColor.Blue,
    Linetype = Linetype.Center
};

Layer layer2 = new("Layer2")
{
    Color = AciColor.Red
};

// blocks needs an special attention
Layer layer3 = new("Layer3")
{
    Color = AciColor.Yellow
};

Circle circle = new(Vector3.Zero, 15)
{
    // it is always recommended that all block entities will be located in layer 0, but this is up to the user.
    Layer = new Layer("circle")
    {
        Color = AciColor.Green
    }
};

Block block = new("MyBlock");
block.Entities.Add(circle);
AttributeDefinition attdef = new("NewAttribute");

block.AttributeDefinitions.Add(attdef);

Insert insert = new(block, new Vector2(5, 5));
insert.Attributes[0].Style = new TextStyle("MyTextStyle", "Arial.ttf");

dxf.Entities.Add(insert);

dxf.Save("style.dxf");
DxfDocument dxf2;
dxf2 = DxfDocument.Load("style.dxf");

dxf.Entities.Remove(circle);

Vector3 p1 = new(0, 0, 0);
Vector3 p2 = new(5, 5, 0);
Line line = new(p1, p2);

dxf.Entities.Add(line);

DimensionStyle myStyle = new("MyStyle")
{
    TextStyle = new TextStyle("MyTextStyle", "Tahoma.ttf"),
    DimSuffix = "mm",
    LengthPrecision = 2
};
double offset = 7;
LinearDimension dimX = new(line, offset, 0.0, Vector3.UnitZ, myStyle);
dimX.Rotation += 30.0;
LinearDimension dimY = new(line, offset, 90.0, Vector3.UnitZ, myStyle);
dimY.Rotation += 30.0;

dxf.Entities.Add(dimX);
dxf.Entities.Add(dimY);

dxf.Save("style2.dxf");
dxf2 = DxfDocument.Load("style2.dxf");


dxf.Entities.Remove(dimX);
dxf.Entities.Remove(dimY);

bool ok;

// we can remove myStyle it was only referenced by dimX and dimY
ok = dxf.DimensionStyles.Remove(myStyle.Name);

// we cannot remove myStyle.TextStyle since it is in use by the internal blocks created by the dimension entities
ok = dxf.Blocks.Remove(dimX.Block.Name);
ok = dxf.Blocks.Remove(dimY.Block.Name);

// no we can remove the unreferenced textStyle
ok = dxf.TextStyles.Remove(myStyle.TextStyle.Name);

dxf.Save("style3.dxf");
dxf2 = DxfDocument.Load("style3.dxf");
