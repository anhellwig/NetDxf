using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using System.Diagnostics;

Layer layer1 = new("layer1");
Layer layer2 = new("layer2");
Layer layer3 = new("layer3");

Linetype linetype1 = Linetype.Dot;
Linetype linetype2 = Linetype.Dashed;

Line line = new(Vector2.Zero, Vector2.UnitX)
{
    Layer = layer1,
    Linetype = linetype1
};

DxfDocument doc = new();
doc.Entities.Add(line);

// if the layer does not exist in the document it will be added automatically
line.Layer = layer2;
Debug.Assert(ReferenceEquals(line.Layer, doc.Layers[line.Layer.Name]), "References are not equal.");

// you can always add it first
doc.Layers.Add(layer3);
// layer3 is defined in the document
line.Layer = layer3;
Debug.Assert(ReferenceEquals(line.Layer, doc.Layers[line.Layer.Name]), "References are not equal.");

// same thing is applicable to line types
line.Linetype = linetype2;
Debug.Assert(ReferenceEquals(line.Linetype, doc.Linetypes[line.Linetype.Name]), "References are not equal.");

doc.Save("entity.dxf");

// it is also possible to rename table objects
layer1.Name = "New layer1 name";
linetype1.Name = "DotDot";

// this operation is illegal, you cannot rename reserved table objects.
//doc.Layers[Layer.DefaultName].Name = "NewName";

doc.Save("test.dxf");
