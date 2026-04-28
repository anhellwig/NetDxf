using netDxf;
using netDxf.Entities;
using netDxf.Tables;
using netDxf.Units;

// NOTE: Please keep in mind that I have not tested all possibilities and combinations.
// If you find any issue or weird behavior with them let me know.

DxfDocument doc = new();
doc.DrawingVariables.LwDisplay = true;

DimensionStyle style = new("MyStyle")
{
    // the style properties DIMBLK and DIMSAH has been deleted, now they will be handle automatically when the style DimArrow1 and DimArrow2 point to the same block,
    // remember two blocks are considered equal if both have the same name
    // sample:
    DimArrow1 = DimensionArrowhead.Dot
};
style.DimArrow2 = style.DimArrow1;
style.LeaderArrow = DimensionArrowhead.Box;
doc.DimensionStyles.Add(style);
doc.DrawingVariables.DimStyle = style.Name;

Line line1 = new(new Vector2(-5, 0), new Vector2(5, 0))
{
    Layer = new Layer("Reference line")
    {
        Color = AciColor.Green
    }
};
doc.Entities.Add(line1);

// any style override added to the list will override the default value defined in the dimension or leader style.
// they work as way as the DimensionStyle and there is one DimensionStyleOverrideType per each DimensionStyle property
// there is one exception:
// the dimension style properties DIMBLK and DIMSAH are not available.
// the overrides always make use of the DIMBLK1 and DIMBLK2 setting the DIMSAH to true even when both arrow ends are the same.
AlignedDimension dim = new(line1, 2.5);
// we can add a dimension style override from its type and value, internally a new DimensionStyleOverride will be created from both arguments
dim.StyleOverrides.Add(DimensionStyleOverrideType.DimLineColor, AciColor.Blue);
// or creating the DimensionStyleOverride first and adding it
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.ArrowSize, style.ArrowSize * 5.0));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.ExtLine1Off, true));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.ExtLine2Off, true));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimPrefix, "My value "));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimSuffix, "mm"));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DecimalSeparator, ':'));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.SuppressLinearLeadingZeros, true));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.SuppressLinearTrailingZeros, false));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimLine1Off, true));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimLine2Off, true));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimArrow1, null));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimArrow2, DimensionArrowhead.ArchitecturalTick));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimLineLinetype, Linetype.Dashed));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimLineLineweight, Lineweight.W140));
dim.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimAngularUnits, AngleUnitType.Radians));

doc.Entities.Add(dim);

Leader leader = new("This is a line", new List<Vector2> { new(0, 0), new(2.5, -2.5) });
leader.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.LeaderArrow, DimensionArrowhead.BoxFilled));
leader.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimLineColor, AciColor.Red));
doc.Entities.Add(leader);

doc.Save("test.dxf");

// modifying existing style overrides
DxfDocument dxf = DxfDocument.Load("test.dxf");
Dimension dim1 = dxf.Entities.Dimensions.ElementAt(0);
// remove existing style overrides
dim1.StyleOverrides.Remove(DimensionStyleOverrideType.DimPrefix);
dim1.StyleOverrides.Remove(DimensionStyleOverrideType.DecimalSeparator);

// modify an existing style override, if you are sure that type already exists
dim1.StyleOverrides[DimensionStyleOverrideType.ExtLine1Off] = new DimensionStyleOverride(DimensionStyleOverrideType.ExtLine1Off, false);

// to play safe we can check if the style override already exists
DimensionStyleOverride styleOverride;
if (dim1.StyleOverrides.TryGetValue(DimensionStyleOverrideType.ExtLine2Off, out styleOverride))
    dim1.StyleOverrides[styleOverride.Type] = new DimensionStyleOverride(styleOverride.Type, false);

// but we can always try to delete the existing one before adding our new style override
// trying to add two style overrides of the same type it not allowed
dim1.StyleOverrides.Remove(DimensionStyleOverrideType.DimArrow1);
dim1.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimArrow1, DimensionArrowhead.DotBlank));

// if we modify the style overrides of an existing dimension we need to update it, so the block that represents is also updated with the new changes 
dim1.Update();

Leader leader1 = dxf.Entities.Leaders.ElementAt(0);
// we can always remove all exiting style overrides to add new ones
leader1.StyleOverrides.Clear();
leader1.StyleOverrides.Add(new DimensionStyleOverride(DimensionStyleOverrideType.DimLineColor, AciColor.Yellow));

dxf.Save("test compare.dxf");

dxf = DxfDocument.Load("test compare.dxf");
