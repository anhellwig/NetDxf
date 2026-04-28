using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using System.Diagnostics;

DimensionStyle style = new("MyStyle");
Vector2 p1 = new(-2.5, 0);
Vector2 p2 = new(2.5, 0);

LinearDimension dim = new(p1, p2, 4, 0, style);

// This is illegal. Trying to rebuild the dimension block before it has been added to a document will throw an exception
//dim.RebuildBlock();

DxfDocument doc = new();
doc.Entities.Add(dim);

// modifying the dimension style
dim.Style.DimArrow1 = DimensionArrowhead.ArchitecturalTick;
dim.Style.DimArrow2 = dim.Style.DimArrow1;
// if we make any change to the dimension style, we need to manually call the RebuildBlock method to reflect the new changes
// since we will also modify the geometry of the dimension we will rebuild the block latter
//dim.RebuildBlock();

// the same kind of procedure needs to be done when modifying the geometry of a dimension
dim.FirstReferencePoint = new Vector2(-5.0, 0);
dim.SecondReferencePoint = new Vector2(5.0, 0);
// now that all necessary changes has been made, we will rebuild the block.
// this is an expensive operation, use it only when need it.

dim.Style.DimArrow1 = DimensionArrowhead.Box;
dim.Style.DimArrow2 = DimensionArrowhead.ArchitecturalTick;
Debug.Assert(ReferenceEquals(dim.Style.DimArrow1, doc.Blocks[dim.Style.DimArrow1.Name]), "References are not equal.");
Debug.Assert(ReferenceEquals(style.DimArrow2, doc.Blocks[style.DimArrow2.Name]), "References are not equal.");
//dim.Style.DIMBLK = null;

// VERY IMPORTANT: If any change is made to the dimension geometry and/or its style, we need to rebuild the drawing representation
// so the dimension block will reflect the new changes. This is only necessary for dimension that already belongs to a document.
// This process is automatically called when a new dimension is added to a document.
dim.Update();
Debug.Assert(ReferenceEquals(dim.Block, doc.Blocks[dim.Block.Name]));

doc.Save("dimension.dxf");
