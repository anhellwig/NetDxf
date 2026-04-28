using netDxf;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Tables;

bool hasReferences;
bool ok;
int uses;

// The document keeps track of the DxfObjects that reference a TableObject
DxfDocument doc = new();
Layout layout = new("MyLayout");
doc.Layouts.Add(layout);
doc.Entities.ActiveLayout = layout.Name;

Linetype linetype = Linetype.Dashed;
linetype.Name = "MyLineType";

DimensionStyle style = new("MyStyle")
{
    DimLineLinetype = linetype,
    ExtLine1Linetype = linetype,
    ExtLine2Linetype = linetype
};


doc.DimensionStyles.Add(style);

// The linetype has been referenced by one DxfObject,
// if the linetype does not belong to a document it will always return false.
// This is applicable to all classes that inherit from TableObject.
hasReferences = linetype.HasReferences();

// This returns the same list as: List<DxfObjectReference> linetypeReferences = doc.Linetypes.GetReferences(linetype.Name);
// Its collection is who holds and handles the references, not the actual linetype.
// This method has been added for convenience, it will return null if the linetype does not belong to a document.
// This is applicable to all classes that inherits from TableObject
List<DxfObjectReference> linetypeReferences = linetype.GetReferences();

// The linetype is referenced three times by style
ok = ReferenceEquals(style, linetypeReferences[0].Reference);
uses = linetypeReferences[0].Uses;


Layer layer = new("MyLayer")
{
    Color = AciColor.Yellow
};
Line line1 = new(new Vector2(-10, -10), new Vector2(10, 10))
{
    Layer = layer
};
doc.Entities.Add(line1);
Line line2 = new(new Vector2(-10, 10), new Vector2(10, -10))
{
    Layer = layer
};
doc.Entities.Add(line2);

List<DxfObjectReference> layeReferences = layer.GetReferences();
// The layer "MyLayer" is referenced once by line1 and line2
ok = ReferenceEquals(line1, layeReferences[0].Reference);
uses = layeReferences[0].Uses;
ok = ReferenceEquals(line2, layeReferences[1].Reference);
uses = layeReferences[1].Uses;


AlignedDimension dim1 = new(line1, 2)
{
    Style = style
};
doc.Entities.Add(dim1);
AlignedDimension dim2 = new(line2, 2)
{
    Style = style
};
doc.Entities.Add(dim2);

List<DxfObjectReference> styleReferences = style.GetReferences();
// The dimension style "MyStyle" is referenced once by dim1 and dim2
ok = ReferenceEquals(dim1, styleReferences[0].Reference);
uses = styleReferences[0].Uses;
ok = ReferenceEquals(dim2, styleReferences[1].Reference);
uses = styleReferences[1].Uses;

doc.Save("test.dxf");

List<DxfObjectReference> layoutReferences;
// The layout references will return the block associated with it. It is the same as the layout.AssociatedBlock.
// Although, it is not really useful to pickup the references of the layout since it is easier to do it trough its associated block,
// it is possible to do it due to, that the layout out is handle as TableObject
layoutReferences = layout.GetReferences();
// Removing a layout from the document will also remove all its entities and attribute definitions.
doc.Layouts.Remove(layout);
// If the layout has been removed, it references will return null. It is not in use any more.
layoutReferences = layout.GetReferences();

doc.Save("test1.dxf");
