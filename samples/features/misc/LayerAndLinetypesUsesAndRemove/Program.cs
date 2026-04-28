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

Polyline2D poly = new();
poly.Vertexes.Add(new Polyline2DVertex(0, 0));
poly.Vertexes.Add(new Polyline2DVertex(10, 10));
poly.Vertexes.Add(new Polyline2DVertex(20, 0));
poly.Vertexes.Add(new Polyline2DVertex(30, 10));
poly.Layer = layer1;
dxf.Entities.Add(poly);

Ellipse ellipse = new(new Vector3(2, 2, 0), 5, 3)
{
    Rotation = 30,
    Layer = layer1
};
dxf.Entities.Add(ellipse);

Line line = new(new Vector2(10, 5), new Vector2(-10, -5))
{
    Layer = layer2,
    Linetype = Linetype.DashDot
};
dxf.Entities.Add(line);


bool ok;

// this will return false since layer1 is not empty
ok = dxf.Layers.Remove(layer1.Name);

List<DxfObjectReference> entities = dxf.Layers.GetReferences(layer1);
foreach (DxfObjectReference o in entities)
{
    dxf.Entities.Remove(o.Reference as EntityObject);
}

// now this should return true since layer1 is empty
ok = dxf.Layers.Remove(layer1.Name);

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
block.Layer = new Layer("blockLayer");
AttributeDefinition attdef = new("NewAttribute")
{
    Layer = new Layer("attDefLayer"),
    Linetype = Linetype.Center
};
block.AttributeDefinitions.Add(attdef);

Insert insert = new(block, new Vector2(5, 5))
{
    Layer = layer3
};
insert.Attributes[0].Layer = new Layer("attLayer");
insert.Attributes[0].Linetype = Linetype.Dashed;
dxf.Entities.Add(insert);

dxf.Save("test.dxf");

DxfDocument dxf2 = DxfDocument.Load("test.dxf");

// this list will contain the circle entity
List<DxfObjectReference> dxfObjects;
dxfObjects = dxf.Layers.GetReferences("circle");

// but we cannot removed since it is part of a block
ok = dxf.Entities.Remove(circle);
// we need to remove first the block, but to do this we need to make sure there are no references of that block in the document
dxfObjects = dxf.Blocks.GetReferences(block.Name);
foreach (DxfObjectReference o in dxfObjects)
{
    dxf.Entities.Remove(o.Reference as EntityObject);
}


// now it is safe to remove the block since we do not have more references in the document
ok = dxf.Blocks.Remove(block.Name);
// now it is safe to remove the layer "circle", the circle entity was removed with the block since it was part of it
ok = dxf.Layers.Remove("circle");

// purge all document layers, only empty layers will be removed
dxf.Layers.Clear();

// purge all document line types, only line types without references will be removed
dxf.Linetypes.Clear();

dxf.Save("test2.dxf");
