using netDxf;
using netDxf.Blocks;
using netDxf.Entities;
using netDxf.Objects;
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

dxf.Save("test.dxf");

dxf = DxfDocument.Load("sample.dxf");
List<DxfObjectReference> refs;

foreach (ApplicationRegistry registry in dxf.ApplicationRegistries)
{
    refs = dxf.ApplicationRegistries.GetReferences(registry);
    foreach (DxfObjectReference o in refs)
    {
        if (o.Reference is EntityObject entityObject)
        {
            foreach (KeyValuePair<string, XData> data in entityObject.XData)
            {
                if (data.Key == registry.Name)
                {
                    if (!ReferenceEquals(registry, data.Value.ApplicationRegistry))
                    {
                        Console.WriteLine("Application registry {0} not equal entity to {1}", registry.Name, entityObject.CodeName);
                    }
                }
            }
        }
    }
}

foreach (Block block in dxf.Blocks)
{
    refs = dxf.Blocks.GetReferences(block);
    foreach (DxfObjectReference o in refs)
    {
        if (o.Reference is Insert insert)
        {
            if (!ReferenceEquals(block, insert.Block))
            {
                Console.WriteLine("Block {0} not equal entity to {1}", block.Name, insert.CodeName);
            }
        }
    }
}

foreach (ImageDefinition def in dxf.ImageDefinitions)
{
    refs = dxf.ImageDefinitions.GetReferences(def);
    foreach (DxfObjectReference o in refs)
    {
        if (o.Reference is Image image)
        {
            if (!ReferenceEquals(def, image.Definition))
            {
                Console.WriteLine("Image definition {0} not equal entity to {1}", def.Name, image.CodeName);
            }
        }
    }
}

foreach (DimensionStyle dimStyle in dxf.DimensionStyles)
{
    refs = dxf.DimensionStyles.GetReferences(dimStyle);
    foreach (DxfObjectReference o in refs)
    {
        if (o.Reference is Dimension dimension)
        {
            if (!ReferenceEquals(dimStyle, dimension.Style))
            {
                Console.WriteLine("Dimension style {0} not equal entity to {1}", dimStyle.Name, dimension.CodeName);
            }
        }
    }
}

foreach (Group g in dxf.Groups)
{
    refs = dxf.Groups.GetReferences(g);
    foreach (DxfObjectReference o in refs)
    {
        // no references
    }
}

foreach (UCS u in dxf.UCSs)
{
    refs = dxf.UCSs.GetReferences(u);
    foreach (DxfObjectReference o in refs)
    {
        // no references
    }
}

foreach (TextStyle style in dxf.TextStyles)
{
    refs = dxf.TextStyles.GetReferences(style);
    foreach (DxfObjectReference o in refs)
    {
        if (o.Reference is Text text)
        {
            if (!ReferenceEquals(style, text.Style))
            {
                Console.WriteLine("Text style {0} not equal entity to {1}", style.Name, text.CodeName);
            }
        }

        if (o.Reference is MText mText)
        {
            if (!ReferenceEquals(style, mText.Style))
            {
                Console.WriteLine("Text style {0} not equal entity to {1}", style.Name, mText.CodeName);
            }
        }

        if (o.Reference is DimensionStyle dimensionStyle)
        {
            if (!ReferenceEquals(style, dimensionStyle.TextStyle))
            {
                Console.WriteLine("Text style {0} not equal entity to {1}", style.Name, dimensionStyle.CodeName);
            }
        }
    }
}

foreach (Layer layer in dxf.Layers)
{
    refs = dxf.Layers.GetReferences(layer);
    foreach (DxfObjectReference o in refs)
    {
        if (o.Reference is Block block)
        {
            if (!ReferenceEquals(layer, block.Layer))
            {
                Console.WriteLine("Layer {0} not equal entity to {1}", layer.Name, block.CodeName);
            }
        }
        if (o.Reference is EntityObject entityObject)
        {
            if (!ReferenceEquals(layer, entityObject.Layer))
            {
                Console.WriteLine("Layer {0} not equal entity to {1}", layer.Name, entityObject.CodeName);
            }
        }
    }
}

foreach (Linetype lType in dxf.Linetypes)
{
    refs = dxf.Linetypes.GetReferences(lType);
    foreach (DxfObjectReference o in refs)
    {
        if (o.Reference is Layer layer)
        {
            if (!ReferenceEquals(lType, layer.Linetype))
            {
                Console.WriteLine("Line type {0} not equal to {1}", lType.Name, layer.CodeName);
            }
        }
        if (o.Reference is MLineStyle style)
        {
            foreach (MLineStyleElement e in style.Elements)
            {
                if (!ReferenceEquals(lType, e.Linetype))
                {
                    Console.WriteLine("Line type {0} not equal to {1}", lType.Name, style.CodeName);
                }
            }
        }
        if (o.Reference is EntityObject entityObject)
        {
            if (!ReferenceEquals(lType, entityObject.Linetype))
            {
                Console.WriteLine("Line type {0} not equal entity to {1}", lType.Name, entityObject.CodeName);
            }
        }
    }
}
