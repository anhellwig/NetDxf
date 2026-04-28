using netDxf;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Tables;

// transparencies can only be applied to entities and layer
Layer layer = new("Layer with transparency")
{
    Color = new AciColor(System.Drawing.Color.MediumVioletRed)
};
// the transparency is expressed in percentage. Initially all Transparency values are initialized as ByLayer.
layer.Transparency.Value = 50;
// You cannot use the reserved values 0 and 100 that represents ByLayer and ByBlock. Use Transparency.ByLayer and Transparency.ByBlock
// this behavior is similar to the index in AciColor or the weight in Lineweight
// this is wrong and will rise and exception
//layer.Transparency.Value = 0;
// this is ok
//layer.Transparency = Transparency.ByLayer;

// this line will use the transparency defined in the layer to which it belongs
Line line1 = new(new Vector2(-5, -5), new Vector2(5, 5))
{
    Layer = layer
};

// this line will use its own transparency
Line line2 = new(new Vector2(-5, 5), new Vector2(5, -5));
line2.Transparency.Value = 80;

// transparency as the true color is not supported by AutoCad2000 database version
DxfDocument dxf = new(DxfVersion.AutoCad2004);
dxf.Entities.Add(line1);
dxf.Entities.Add(line2);

dxf.Save("TransparencySample.dxf");

dxf = DxfDocument.Load("TransparencySample.dxf");
