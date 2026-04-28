using netDxf;
using netDxf.Blocks;
using netDxf.Collections;
using netDxf.Entities;
using netDxf.Header;
using netDxf.Objects;
using netDxf.Tables;
using System.Diagnostics;

const string file = "sample.dxf";
//const string file = "sample binary.dxf";

// optionally you can save the information to a text file
const string logFile = "";
TextWriter? writer = null;
if (!string.IsNullOrEmpty(logFile))
{
    writer = new StreamWriter(File.Create(logFile));
    Console.SetOut(writer);
}

// check if the dxf actually exists
FileInfo fileInfo = new(file);

if (!fileInfo.Exists)
{
    Console.WriteLine("THE FILE {0} DOES NOT EXIST", file);
    Console.WriteLine();

    FlushLogOrWait();
    return 0;
}

DxfVersion dxfVersion = DxfDocument.CheckDxfFileVersion(file, out bool isBinary);

// check if the file is a dxf
if (dxfVersion == DxfVersion.Unknown)
{
    Console.WriteLine("THE FILE {0} IS NOT A VALID DXF OR THE DXF DOES NOT INCLUDE VERSION INFORMATION IN THE HEADER SECTION", file);
    Console.WriteLine();

    FlushLogOrWait();
    return 0;
}

// check if the dxf file version is supported
if (dxfVersion < DxfVersion.AutoCad2000)
{
    Console.WriteLine("THE FILE {0} IS NOT A SUPPORTED DXF", file);
    Console.WriteLine();

    Console.WriteLine("FILE VERSION: {0}", dxfVersion);
    Console.WriteLine();

    FlushLogOrWait();
    return 0;
}

Stopwatch watch = new();
watch.Start();
DxfDocument dxf = DxfDocument.Load(file, ["./Support"]);
watch.Stop();

// check if there has been any problems loading the file,
// this might be the case of a corrupt file or a problem in the library
if (dxf == null)
{
    Console.WriteLine("ERROR LOADING {0}", file);
    Console.WriteLine();

    Console.WriteLine("Press a key to continue...");
    Console.ReadLine();

    FlushLogOrWait();
    return 0;
}

// the dxf has been properly loaded, let's show some information about it
Console.WriteLine("FILE NAME: {0}", file);
Console.WriteLine("\tbinary DXF: {0}", isBinary);
Console.WriteLine("\tloading time: {0} seconds", watch.ElapsedMilliseconds / 1000.0);
Console.WriteLine();
Console.WriteLine("FILE VERSION: {0}", dxf.DrawingVariables.AcadVer);
Console.WriteLine();
Console.WriteLine("FILE COMMENTS: {0}", dxf.Comments.Count);
foreach (string? o in dxf.Comments)
{
    Console.WriteLine("\t{0}", o);
}
Console.WriteLine();
Console.WriteLine("FILE TIME:");
Console.WriteLine("\tdrawing created (UTC): {0}.{1}", dxf.DrawingVariables.TduCreate, dxf.DrawingVariables.TduCreate.Millisecond.ToString("000"));
Console.WriteLine("\tdrawing last update (UTC): {0}.{1}", dxf.DrawingVariables.TduUpdate, dxf.DrawingVariables.TduUpdate.Millisecond.ToString("000"));
Console.WriteLine("\tdrawing edition time: {0}", dxf.DrawingVariables.TdinDwg);
Console.WriteLine();
Console.WriteLine("APPLICATION REGISTRIES: {0}", dxf.ApplicationRegistries.Count);
foreach (ApplicationRegistry? o in dxf.ApplicationRegistries)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.ApplicationRegistries.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("LAYERS: {0}", dxf.Layers.Count);
foreach (Layer? o in dxf.Layers)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.Layers.GetReferences(o).Count);
    Debug.Assert(ReferenceEquals(o.Linetype, dxf.Linetypes[o.Linetype.Name]), "Object reference not equal.");
}
Console.WriteLine();

Console.WriteLine("LINE TYPES: {0}", dxf.Linetypes.Count);
foreach (Linetype? o in dxf.Linetypes)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.Linetypes.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("TEXT STYLES: {0}", dxf.TextStyles.Count);
foreach (TextStyle? o in dxf.TextStyles)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.TextStyles.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("SHAPE STYLES: {0}", dxf.ShapeStyles.Count);
foreach (ShapeStyle? o in dxf.ShapeStyles)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.ShapeStyles.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("DIMENSION STYLES: {0}", dxf.DimensionStyles.Count);
foreach (DimensionStyle? o in dxf.DimensionStyles)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.DimensionStyles.GetReferences(o.Name).Count);

    Debug.Assert(ReferenceEquals(o.TextStyle, dxf.TextStyles[o.TextStyle.Name]), "Object reference not equal.");
    Debug.Assert(ReferenceEquals(o.DimLineLinetype, dxf.Linetypes[o.DimLineLinetype.Name]), "Object reference not equal.");
    Debug.Assert(ReferenceEquals(o.ExtLine1Linetype, dxf.Linetypes[o.ExtLine1Linetype.Name]), "Object reference not equal.");
    Debug.Assert(ReferenceEquals(o.ExtLine2Linetype, dxf.Linetypes[o.ExtLine2Linetype.Name]), "Object reference not equal.");
    if (o.DimArrow1 != null) Debug.Assert(ReferenceEquals(o.DimArrow1, dxf.Blocks[o.DimArrow1.Name]), "Object reference not equal.");
    if (o.DimArrow2 != null) Debug.Assert(ReferenceEquals(o.DimArrow2, dxf.Blocks[o.DimArrow2.Name]), "Object reference not equal.");
}
Console.WriteLine();

Console.WriteLine("MLINE STYLES: {0}", dxf.MlineStyles.Count);
foreach (MLineStyle? o in dxf.MlineStyles)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.MlineStyles.GetReferences(o.Name).Count);
    foreach (MLineStyleElement? e in o.Elements)
    {
        Debug.Assert(ReferenceEquals(e.Linetype, dxf.Linetypes[e.Linetype.Name]), "Object reference not equal.");
    }
}
Console.WriteLine();

Console.WriteLine("UCSs: {0}", dxf.UCSs.Count);
foreach (UCS? o in dxf.UCSs)
{
    Console.WriteLine("\t{0}", o.Name);
}
Console.WriteLine();

Console.WriteLine("BLOCKS: {0}", dxf.Blocks.Count);
foreach (Block? o in dxf.Blocks)
{
    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.Blocks.GetReferences(o.Name).Count);
    Debug.Assert(ReferenceEquals(o.Layer, dxf.Layers[o.Layer.Name]), "Object reference not equal.");

    foreach (EntityObject? e in o.Entities)
    {
        Debug.Assert(ReferenceEquals(e.Layer, dxf.Layers[e.Layer.Name]), "Object reference not equal.");
        Debug.Assert(ReferenceEquals(e.Linetype, dxf.Linetypes[e.Linetype.Name]), "Object reference not equal.");
        Debug.Assert(ReferenceEquals(e.Owner, dxf.Blocks[o.Name]), "Object reference not equal.");
        foreach (XData? x in e.XData.Values)
        {
            Debug.Assert(ReferenceEquals(x.ApplicationRegistry, dxf.ApplicationRegistries[x.ApplicationRegistry.Name]), "Object reference not equal.");
        }

        if (e is Text txt)
        {
            Debug.Assert(ReferenceEquals(txt.Style, dxf.TextStyles[txt.Style.Name]), "Object reference not equal.");
        }

        if (e is MText mtxt)
        {
            Debug.Assert(ReferenceEquals(mtxt.Style, dxf.TextStyles[mtxt.Style.Name]), "Object reference not equal.");
        }

        if (e is Dimension dim)
        {
            Debug.Assert(ReferenceEquals(dim.Style, dxf.DimensionStyles[dim.Style.Name]), "Object reference not equal.");
            Debug.Assert(ReferenceEquals(dim.Block, dxf.Blocks[dim.Block.Name]), "Object reference not equal.");
        }

        if (e is MLine mline)
        {
            Debug.Assert(ReferenceEquals(mline.Style, dxf.MlineStyles[mline.Style.Name]), "Object reference not equal.");
        }

        if (e is Image img)
        {
            Debug.Assert(ReferenceEquals(img.Definition, dxf.ImageDefinitions[img.Definition.Name]), "Object reference not equal.");
        }

        if (e is Insert ins)
        {
            Debug.Assert(ReferenceEquals(ins.Block, dxf.Blocks[ins.Block.Name]), "Object reference not equal.");
            foreach (netDxf.Entities.Attribute? a in ins.Attributes)
            {
                Debug.Assert(ReferenceEquals(a.Layer, dxf.Layers[a.Layer.Name]), "Object reference not equal.");
                Debug.Assert(ReferenceEquals(a.Linetype, dxf.Linetypes[a.Linetype.Name]), "Object reference not equal.");
                Debug.Assert(ReferenceEquals(a.Style, dxf.TextStyles[a.Style.Name]), "Object reference not equal.");
            }
        }
    }

    foreach (AttributeDefinition? a in o.AttributeDefinitions.Values)
    {
        Debug.Assert(ReferenceEquals(a.Layer, dxf.Layers[a.Layer.Name]), "Object reference not equal.");
        Debug.Assert(ReferenceEquals(a.Linetype, dxf.Linetypes[a.Linetype.Name]), "Object reference not equal.");
        foreach (XData? x in a.XData.Values)
        {
            Debug.Assert(ReferenceEquals(x.ApplicationRegistry, dxf.ApplicationRegistries[x.ApplicationRegistry.Name]), "Object reference not equal.");
        }
    }
}
Console.WriteLine();

Console.WriteLine("LAYOUTS: {0}", dxf.Layouts.Count);
foreach (Layout? o in dxf.Layouts)
{
    Debug.Assert(ReferenceEquals(o.AssociatedBlock, dxf.Blocks[o.AssociatedBlock.Name]), "Object reference not equal.");

    Console.WriteLine("\t{0}; References count: {1}", o.Name, dxf.Layouts.GetReferences(o.Name).Count);
    EntityCollection entities = dxf.Layouts[o.Name].AssociatedBlock.Entities;
    foreach (EntityObject? e in entities)
    {
        Debug.Assert(ReferenceEquals(e.Layer, dxf.Layers[e.Layer.Name]), "Object reference not equal.");
        Debug.Assert(ReferenceEquals(e.Linetype, dxf.Linetypes[e.Linetype.Name]), "Object reference not equal.");
        Debug.Assert(ReferenceEquals(e.Owner, dxf.Blocks[o.AssociatedBlock.Name]), "Object reference not equal.");
        foreach (XData? x in e.XData.Values)
        {
            Debug.Assert(ReferenceEquals(x.ApplicationRegistry, dxf.ApplicationRegistries[x.ApplicationRegistry.Name]), "Object reference not equal.");
        }

        if (e is Text txt)
        {
            Debug.Assert(ReferenceEquals(txt.Style, dxf.TextStyles[txt.Style.Name]), "Object reference not equal.");
        }

        if (e is MText mtxt)
        {
            Debug.Assert(ReferenceEquals(mtxt.Style, dxf.TextStyles[mtxt.Style.Name]), "Object reference not equal.");
        }

        if (e is Dimension dim)
        {
            Debug.Assert(ReferenceEquals(dim.Style, dxf.DimensionStyles[dim.Style.Name]), "Object reference not equal.");
            Debug.Assert(ReferenceEquals(dim.Block, dxf.Blocks[dim.Block.Name]), "Object reference not equal.");
        }

        if (e is MLine mline)
        {
            Debug.Assert(ReferenceEquals(mline.Style, dxf.MlineStyles[mline.Style.Name]), "Object reference not equal.");
        }

        if (e is Image img)
        {
            Debug.Assert(ReferenceEquals(img.Definition, dxf.ImageDefinitions[img.Definition.Name]), "Object reference not equal.");
        }

        if (e is Insert ins)
        {
            Debug.Assert(ReferenceEquals(ins.Block, dxf.Blocks[ins.Block.Name]), "Object reference not equal.");
            foreach (netDxf.Entities.Attribute? a in ins.Attributes)
            {
                Debug.Assert(ReferenceEquals(a.Layer, dxf.Layers[a.Layer.Name]), "Object reference not equal.");
                Debug.Assert(ReferenceEquals(a.Linetype, dxf.Linetypes[a.Linetype.Name]), "Object reference not equal.");
                Debug.Assert(ReferenceEquals(a.Style, dxf.TextStyles[a.Style.Name]), "Object reference not equal.");
            }
        }
    }
}
Console.WriteLine();

Console.WriteLine("IMAGE DEFINITIONS: {0}", dxf.ImageDefinitions.Count);
foreach (ImageDefinition? o in dxf.ImageDefinitions)
{
    Console.WriteLine("\t{0}; File name: {1}; References count: {2}", o.Name, o.File, dxf.ImageDefinitions.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("DGN UNDERLAY DEFINITIONS: {0}", dxf.UnderlayDgnDefinitions.Count);
foreach (UnderlayDgnDefinition? o in dxf.UnderlayDgnDefinitions)
{
    Console.WriteLine("\t{0}; File name: {1}; References count: {2}", o.Name, o.File, dxf.UnderlayDgnDefinitions.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("DWF UNDERLAY DEFINITIONS: {0}", dxf.UnderlayDwfDefinitions.Count);
foreach (UnderlayDwfDefinition? o in dxf.UnderlayDwfDefinitions)
{
    Console.WriteLine("\t{0}; File name: {1}; References count: {2}", o.Name, o.File, dxf.UnderlayDwfDefinitions.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("PDF UNDERLAY DEFINITIONS: {0}", dxf.UnderlayPdfDefinitions.Count);
foreach (UnderlayPdfDefinition? o in dxf.UnderlayPdfDefinitions)
{
    Console.WriteLine("\t{0}; File name: {1}; References count: {2}", o.Name, o.File, dxf.UnderlayPdfDefinitions.GetReferences(o.Name).Count);
}
Console.WriteLine();

Console.WriteLine("GROUPS: {0}", dxf.Groups.Count);
foreach (Group? o in dxf.Groups)
{
    Console.WriteLine("\t{0}; Entities count: {1}", o.Name, o.Entities.Count);
}
Console.WriteLine();

Console.WriteLine("ATTRIBUTE DEFINITIONS for the \"Model\" Layout: {0}", dxf.Layouts[Layout.ModelSpaceName].AssociatedBlock.AttributeDefinitions.Count);
foreach (KeyValuePair<string, AttributeDefinition> o in dxf.Layouts[Layout.ModelSpaceName].AssociatedBlock.AttributeDefinitions)
{
    Console.WriteLine("\tTag: {0}", o.Value.Tag);
}
Console.WriteLine();

Console.WriteLine("ENTITIES for the Active Layout = {0}:", dxf.Entities.ActiveLayout);
Console.WriteLine("\t{0}; count: {1}", EntityType.Arc, dxf.Entities.Arcs.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Circle, dxf.Entities.Circles.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Dimension, dxf.Entities.Dimensions.Count());
foreach (Dimension? a in dxf.Entities.Dimensions)
{
    foreach (DimensionStyleOverride? styleOverride in a.StyleOverrides.Values)
    {
        switch (styleOverride.Type)
        {
            case DimensionStyleOverrideType.DimLineLinetype:
                Debug.Assert(ReferenceEquals(styleOverride.Value as Linetype, dxf.Linetypes[((Linetype)styleOverride.Value!).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.ExtLine1Linetype:
                Debug.Assert(ReferenceEquals(styleOverride.Value as Linetype, dxf.Linetypes[((Linetype)styleOverride.Value!).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.ExtLine2Linetype:
                Debug.Assert(ReferenceEquals(styleOverride.Value as Linetype, dxf.Linetypes[((Linetype)styleOverride.Value!).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.TextStyle:
                Debug.Assert(ReferenceEquals(styleOverride.Value as TextStyle, dxf.TextStyles[((TextStyle)styleOverride.Value!).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.LeaderArrow:
                Debug.Assert(ReferenceEquals(styleOverride.Value as Block, dxf.Blocks[((Block)styleOverride.Value!).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.DimArrow1:
                if (styleOverride.Value == null) break;
                Debug.Assert(ReferenceEquals((Block)styleOverride.Value, dxf.Blocks[((Block)styleOverride.Value).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.DimArrow2:
                if (styleOverride.Value == null) break;
                Debug.Assert(ReferenceEquals((Block)styleOverride.Value, dxf.Blocks[((Block)styleOverride.Value).Name]), "Object reference not equal.");
                break;
        }
    }
}
Console.WriteLine("\t{0}; count: {1}", EntityType.Ellipse, dxf.Entities.Ellipses.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Face3D, dxf.Entities.Faces3D.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Hatch, dxf.Entities.Hatches.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Image, dxf.Entities.Images.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Insert, dxf.Entities.Inserts.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Leader, dxf.Entities.Leaders.Count());
foreach (Leader? a in dxf.Entities.Leaders)
{
    foreach (DimensionStyleOverride? styleOverride in a.StyleOverrides.Values)
    {
        switch (styleOverride.Type)
        {
            case DimensionStyleOverrideType.DimLineLinetype:
                Debug.Assert(ReferenceEquals((Linetype)styleOverride.Value, dxf.Linetypes[((Linetype)styleOverride.Value).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.ExtLine1Linetype:
                Debug.Assert(ReferenceEquals((Linetype)styleOverride.Value, dxf.Linetypes[((Linetype)styleOverride.Value).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.ExtLine2Linetype:
                Debug.Assert(ReferenceEquals((Linetype)styleOverride.Value, dxf.Linetypes[((Linetype)styleOverride.Value).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.TextStyle:
                Debug.Assert(ReferenceEquals((TextStyle)styleOverride.Value, dxf.TextStyles[((TextStyle)styleOverride.Value).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.LeaderArrow:
                Debug.Assert(ReferenceEquals((Block)styleOverride.Value, dxf.Blocks[((Block)styleOverride.Value).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.DimArrow1:
                Debug.Assert(ReferenceEquals((Block)styleOverride.Value, dxf.Blocks[((Block)styleOverride.Value).Name]), "Object reference not equal.");
                break;
            case DimensionStyleOverrideType.DimArrow2:
                Debug.Assert(ReferenceEquals((Block)styleOverride.Value, dxf.Blocks[((Block)styleOverride.Value).Name]), "Object reference not equal.");
                break;
        }
    }
}
Console.WriteLine("\t{0}; count: {1}", EntityType.Line, dxf.Entities.Lines.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Mesh, dxf.Entities.Meshes.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.MLine, dxf.Entities.MLines.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.MText, dxf.Entities.MTexts.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Point, dxf.Entities.Points.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.PolyfaceMesh, dxf.Entities.PolyfaceMeshes.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.PolygonMesh, dxf.Entities.PolygonMeshes.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Polyline2D, dxf.Entities.Polylines2D.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Polyline3D, dxf.Entities.Polylines3D.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Shape, dxf.Entities.Shapes.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Solid, dxf.Entities.Solids.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Spline, dxf.Entities.Splines.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Text, dxf.Entities.Texts.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Ray, dxf.Entities.Rays.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Underlay, dxf.Entities.Underlays.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Viewport, dxf.Entities.Viewports.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.Wipeout, dxf.Entities.Wipeouts.Count());
Console.WriteLine("\t{0}; count: {1}", EntityType.XLine, dxf.Entities.XLines.Count());
Console.WriteLine();

// the dxf version is controlled by the DrawingVariables property of the dxf document,
// also a HeaderVariables instance or a DxfVersion can be passed to the constructor to initialize a new DxfDocument.
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2018;
watch.Reset();
watch.Start();
dxf.Save("sample 2018.dxf");
watch.Stop();
Console.WriteLine();
Console.WriteLine("DXF version AutoCad2018 saved in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2013;
watch.Reset();
watch.Start();
dxf.Save("sample 2013.dxf");
watch.Stop();
Console.WriteLine();
Console.WriteLine("DXF version AutoCad2013 saved in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
watch.Reset();
watch.Start();
dxf.Save("sample 2010.dxf");
watch.Stop();
Console.WriteLine();
Console.WriteLine("DXF version AutoCad2010 saved in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2007;
watch.Reset();
watch.Start();
dxf.Save("sample 2007.dxf");
watch.Stop();
Console.WriteLine();
Console.WriteLine("DXF version AutoCad2007 saved in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2004;
watch.Reset();
watch.Start();
dxf.Save("sample 2004.dxf");
watch.Stop();
Console.WriteLine();
Console.WriteLine("DXF version AutoCad2004 saved in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2000;
watch.Reset();
watch.Start();
dxf.Save("sample 2000.dxf");
watch.Stop();
Console.WriteLine();
Console.WriteLine("DXF version AutoCad2000 saved in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

// saving to binary dxf
dxf.DrawingVariables.AcadVer = DxfVersion.AutoCad2010;
watch.Reset();
watch.Start();
dxf.Save("binary test.dxf", true);
watch.Stop();
Console.WriteLine();
Console.WriteLine("Binary DXF version AutoCad2010 saved in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

watch.Reset();
watch.Start();
DxfDocument _ = DxfDocument.Load("binary test.dxf", ["./Support"]);
watch.Stop();
Console.WriteLine();
Console.WriteLine("Binary DXF version AutoCad2010 loaded in {0} seconds", watch.ElapsedMilliseconds / 1000.0);

FlushLogOrWait();
return 0;

void FlushLogOrWait()
{
    if (writer != null)
    {
        writer.Flush();
        writer.Close();
    }
    else
    {
        Console.WriteLine("Press a key to continue...");
        Console.ReadKey();
    }
}
