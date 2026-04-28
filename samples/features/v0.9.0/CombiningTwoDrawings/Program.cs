using netDxf;
using netDxf.Entities;
using netDxf.Tables;

// create first drawing
Line line1 = new(Vector2.Zero, Vector2.UnitX)
{
    Layer = new Layer("Layer01")
    {
        Color = AciColor.Blue
    }
};
DxfDocument dxf1 = new();
dxf1.Entities.Add(line1);
dxf1.Save("drawing01.dxf");

// create second drawing
Line line2 = new(Vector2.Zero, Vector2.UnitY)
{
    Layer = new Layer("Layer02")
    {
        Color = AciColor.Red
    }
};
DxfDocument dxf2 = new();
dxf2.Entities.Add(line2);
dxf2.Save("drawing02.dxf");

// load the drawings that will be combined
DxfDocument source01 = DxfDocument.Load("drawing01.dxf");
DxfDocument source02 = DxfDocument.Load("drawing02.dxf");

// our destination drawing
DxfDocument combined = new();
foreach (Line l in source01.Entities.Lines)
{
    // It is recommended to make a copy of the source line before we can added to the destination drawing
    // if we do not make a copy weird things might happen if we save the original drawing again
    Line copy = (Line)l.Clone();
    combined.Entities.Add(copy);
}

// Another safe way is removing the entity from the original drawing before adding it to the destination drawing
Line line = source02.Entities.Lines.ElementAt(0);
source02.Entities.Remove(line);
combined.Entities.Add(line);

combined.Save("CombinedDrawing.dxf");
