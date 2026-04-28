using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// the lineweight is always defined as 1/100 mm, this property is the equivalent of stroke width, outline width in other programs. Do not confuse with line.Thickness
// it follow the AutoCAD naming style, check the documentation in case of doubt
Line line = new(new Vector3(0, 0, 0), new Vector3(100, 100, 0))
{
    Lineweight = Lineweight.W100 // 1.0 mm
};
Text text = new("Text with lineweight", Vector3.Zero, 10)
{
    Lineweight = Lineweight.W50 // 0.5 mm
};

Layer layer = new("MyLayer")
{
    Lineweight = Lineweight.W200, // 2 mm all entities in the layer with Color.ByLayer will inherit this value
    Color = AciColor.Green
};
Line line2 = new(new Vector3(0, 100, 0), new Vector3(100, 0, 0))
{
    Layer = layer
};

DxfDocument dxf = new();
dxf.Entities.Add(line);
dxf.Entities.Add(line2);
dxf.Entities.Add(text);
dxf.Save("line weight.dxf");
dxf = DxfDocument.Load("line weight.dxf");
