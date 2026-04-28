using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Objects;
using netDxf.Tables;

DxfDocument dxf = new();
Block block = new("BlockWithAttributes")
{
    Layer = new Layer("BlockSample"),

    // It is possible to change the block position, even though it is recommended to keep it at Vector3.Zero,
    // since the block geometry is expressed in local coordinates of the block.
    // The block position defines the base point when inserting an Insert entity.
    Origin = new Vector3(10, 5, 0)
};

// create an attribute definition, the attDef tag must be unique as it is the way to identify the attribute.
// even thought AutoCad allows multiple attribute definition in block definitions, it is not recommended
AttributeDefinition attdef = new("NewAttribute")
{
    // this is the text prompt shown to introduce the attribute value when a new Insert entity is inserted into the drawing
    Prompt = "InfoText",
    // optionally we can set a default value for new Insert entities
    Value = "0",
    // the attribute definition position is in local coordinates to the Insert entity to which it belongs
    Position = new Vector3(1, 1, 0)
};

// modifying directly the text style might not get the desired results. Create one or get one from the text style table, modify it and assign it to the attribute text style.
// one thing to note, if there is already a text style with the assigned name, the existing one in the text style table will override the new one.
//attdef.Style.IsVertical = true;

TextStyle txt = new("MyStyle", "Arial.ttf")
{
    IsVertical = true
};
attdef.Style = txt;
attdef.WidthFactor = 2;
// not all alignment options are available for TTF fonts 
attdef.Alignment = TextAlignment.MiddleCenter;
attdef.Rotation = 90;

// remember, netDxf does not allow adding attribute definitions with the same tag, even thought AutoCad allows this behavior, it is not recommended in anyway.
// internally attributes and their associated attribute definitions are handled through dictionaries,
// and the tags work as ids to easily identify the information stored in the attribute value.
// When reading a file the attributes or attribute definitions with duplicate tags will be automatically removed.
// This is subject to change on public demand, it is possible to reimplement this behavior with simple collections to allow for duplicate tags.
block.AttributeDefinitions.Add(attdef);

// The entities list defines the actual geometry of the block, they are expressed in th block local coordinates
Line line1 = new(new Vector3(-5, -5, 0), new Vector3(5, 5, 0));
Line line2 = new(new Vector3(5, -5, 0), new Vector3(-5, 5, 0));
block.Entities.Add(line1);
block.Entities.Add(line2);

// You can check the entity ownership with:
Block line1Owner = line1.Owner;
Block line2Owner = line2.Owner;
// in this example line1Oner = line2Owner = block
// As explained in the PaperSpace() sample, the layout associated with a common block will always be null
Layout associatedLayout = line1.Owner.Record.Layout;
// associatedLayout = null

// create an Insert entity with the block definition, during the initialization the Insert attributes list will be created with the default attdef properties
Insert insert1 = new(block)
{
    Position = new Vector3(5, 5, 5),
    Normal = new Vector3(1, 1, 1),
    Rotation = 45
};

// When the insert position, rotation, normal and/or scale are modified we need to transform the attributes.
// It is not recommended to manually change the attribute position and orientation and let the Insert entity handle the transformations to maintain them in the same local position.
// In this particular case we have changed the position, normal and rotation.
insert1.TransformAttributes();

// Once the insert has been created we can modify the attributes properties, the list cannot be modified only the items stored in it
insert1.Attributes[0].Value = 24.ToString();

// Modifying directly the layer might not get the desired results. Create one or get one from the layers table, modify it and assign it to the insert
// One thing to note, if there is already a layer with the same name, the existing one in the layers table will override the new one, when the entity is added to the document.
Layer layer = new("MyInsertLayer");
layer.Color.Index = 4;

// optionally we can add the new layer to the document, if not the new layer will be added to the Layers collection when the insert entity is added to the document
// in case a new layer is found in the list the add method will return the layer already stored in the list
// this behavior is similar for all TableObject elements, all table object names must be unique (case insensitive)
layer = dxf.Layers.Add(layer);

// assign the new layer to the insert
insert1.Layer = layer;

// add the entity to the document
dxf.Entities.Add(insert1);

// create a second insert entity
// the constructor will automatically reposition the insert2 attributes to the insert local position
Insert insert2 = new(block, new Vector3(10, 5, 0));

// as before now we can change the insert2 attribute value
insert2.Attributes[0].Value = 34.ToString();

// additionally we can insert extended data information
XData xdata1 = new(new ApplicationRegistry("netDxf"));
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata1.XDataRecord.Add(XDataRecord.OpenControlString);
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionX, 0.0));
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionY, 0.0));
xdata1.XDataRecord.Add(new XDataRecord(XDataCode.WorldSpacePositionZ, 0.0));
xdata1.XDataRecord.Add(XDataRecord.CloseControlString);

insert2.XData.Add(xdata1);
dxf.Entities.Add(insert2);

// all entities support this feature
XData xdata2 = new(new ApplicationRegistry("MyApplication1"));
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata2.XDataRecord.Add(XDataRecord.OpenControlString);
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.String, "string record"));
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.Real, 15.5));
xdata2.XDataRecord.Add(new XDataRecord(XDataCode.Int32, 350));
xdata2.XDataRecord.Add(XDataRecord.CloseControlString);

// multiple extended data entries might be added
XData xdata3 = new(new ApplicationRegistry("MyApplication2"));
xdata3.XDataRecord.Add(new XDataRecord(XDataCode.String, "extended data with netDxf"));
xdata3.XDataRecord.Add(XDataRecord.OpenControlString);
xdata3.XDataRecord.Add(new XDataRecord(XDataCode.String, "string record"));
xdata3.XDataRecord.Add(new XDataRecord(XDataCode.Real, 15.5));
xdata3.XDataRecord.Add(new XDataRecord(XDataCode.Int32, 350));
xdata3.XDataRecord.Add(XDataRecord.CloseControlString);

Circle circle = new(Vector3.Zero, 5)
{
    Layer = new Layer("MyCircleLayer")
    {
        // AutoCad 2000 does not support true colors, in that case an approximated color index will be used instead
        Color = new AciColor(System.Drawing.Color.MediumSlateBlue)
    }
};
circle.XData.Add(xdata2);
circle.XData.Add(xdata3);

dxf.Entities.Add(circle);

dxf.Save("BlockWithAttributes.dxf");
DxfDocument dxfLoad = DxfDocument.Load("BlockWithAttributes.dxf");
