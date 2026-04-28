using netDxf;
using netDxf.Entities;
using netDxf.Tables;

DimensionStyle style = DimensionStyle.Iso25;
Vector2 ref1 = Vector2.Zero;
Vector2 ref2 = new(50, 10);
double offset = 10;

// create a dimension
AlignedDimension dim = new(ref1, ref2, offset, style);

DxfDocument doc = new()
{
    // this will specify that we want to generate the associated blocks that represent the dimension drawing.
    // by default it is set to false, it will be the responsibility of the program reading the DXF to generate them
    // keep in mind that the generation of the dimension drawing blocks is limited an do not support the full range of options defined by the dimension style
    // it uses the DimenionBlock class for that purpose
    BuildDimensionBlocks = true
};
doc.Entities.Add(dim);
doc.Save("test.dxf");


DxfDocument loaded = DxfDocument.Load("test.dxf");
// if the imported DXF has dimension with blocks drawing blocks, we can erase them setting the dimension Block property to null
foreach (Dimension dimension in loaded.Entities.Dimensions)
{
    dimension.Block = null;
}

// now that the dimensions have no drawing blocks it will be responsibility of the program that loads the DXF to generate them, if it needs it
doc.Save("test compare 1.dxf");


// we can also associate the dimension with our own blocks
// the initial name of the block is irrelevant it will be renamed to accommodate the nomenclature used by the DXF ("*D#" where # is a number)
foreach (Dimension dimension in loaded.Entities.Dimensions)
{
    dimension.Block = DimensionBlock.Build(dimension);
}

doc.Save("test compare 2.dxf");
