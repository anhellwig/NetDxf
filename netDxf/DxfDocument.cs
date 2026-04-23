#region netDxf library licensed under the MIT License

//
//                       netDxf library
// Copyright (c) Daniel Carvajal (haplokuon@gmail.com)
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.
//

#endregion

using System;
using System.Collections.Generic;
using System.IO;
using netDxf.Blocks;
using netDxf.Collections;
using netDxf.Entities;
using netDxf.Header;
using netDxf.IO;
using netDxf.Objects;
using netDxf.Tables;
using Attribute = netDxf.Entities.Attribute;

namespace netDxf;

/// <summary>
/// Represents a document to read and write DXF files.
/// </summary>
/// <remarks>
/// The DxfDocument class derives from DxfObject for convenience of this library not because of the DXF structure.
/// It can contain external data (XData) information, but it is not saved in the DXF.
/// </remarks>
public sealed class DxfDocument :
    DxfObject
{
    private long numHandles;

    // DXF objects added to the document (key: handle, value: DXF object).
    internal ObservableDictionary<string, DxfObject> AddedObjects;

    // keeps track of the dimension blocks generated
    internal int DimensionBlocksIndex;

    // keeps track of the group names generated (this groups have the isUnnamed set to true)
    internal int GroupNamesIndex;

    private RasterVariables rasterVariables;

    /// <summary>
    /// Initializes a new instance of the <c>DxfDocument</c> class.
    /// </summary>
    /// <remarks>The default <see cref="HeaderVariables">drawing variables</see> of the document will be used.</remarks>
    public DxfDocument()
        : this(new HeaderVariables())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>DxfDocument</c> class.
    /// </summary>
    /// <param name="supportFolders">List of the document support folders.</param>
    /// <remarks>The default <see cref="HeaderVariables">drawing variables</see> of the document will be used.</remarks>
    public DxfDocument(IEnumerable<string> supportFolders)
        : this(new HeaderVariables(), supportFolders)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>DxfDocument</c> class.
    /// </summary>
    /// <param name="version">AutoCAD drawing database version number.</param>
    public DxfDocument(DxfVersion version)
        : this(new HeaderVariables { AcadVer = version })
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>DxfDocument</c> class.
    /// </summary>
    /// <param name="version">AutoCAD drawing database version number.</param>
    /// <param name="supportFolders">List of the document support folders.</param>
    public DxfDocument(DxfVersion version, IEnumerable<string> supportFolders)
        : this(new HeaderVariables { AcadVer = version }, supportFolders)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>DxfDocument</c> class.
    /// </summary>
    /// <param name="drawingVariables"><see cref="HeaderVariables">Drawing variables</see> of the document.</param>
    public DxfDocument(HeaderVariables drawingVariables)
        : this(drawingVariables, new List<string>())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>DxfDocument</c> class.
    /// </summary>
    /// <param name="drawingVariables"><see cref="HeaderVariables">Drawing variables</see> of the document.</param>
    /// <param name="supportFolders">List of the document support folders.</param>
    public DxfDocument(HeaderVariables drawingVariables, IEnumerable<string> supportFolders)
        : this(drawingVariables, true, new SupportFolders(supportFolders))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <c>DxfDocument</c> class.
    /// </summary>
    /// <param name="drawingVariables"><see cref="HeaderVariables">Drawing variables</see> of the document.</param>
    /// <param name="createDefaultObjects">Check if the default objects need to be created.</param>
    /// <param name="supportFolders">List of the document support folders.</param>
    internal DxfDocument(HeaderVariables drawingVariables, bool createDefaultObjects, SupportFolders supportFolders)
        : base("DOCUMENT")
    {
        SupportFolders = supportFolders;
        BuildDimensionBlocks = false;
        Comments =
        [
            "DXF file generated by netDxf https://github.com/haplokuon/netDxf, Copyright(C) Daniel Carvajal, Licensed under MIT"
        ];
        Owner = null;
        DrawingVariables = drawingVariables;
        NumHandles = AssignHandle(0);
        DimensionBlocksIndex = -1;
        GroupNamesIndex = 0;
        Entities = new DrawingEntities(this);

        AddedObjects = new ObservableDictionary<string, DxfObject>(StringComparer.InvariantCultureIgnoreCase);
        AddedObjects.BeforeAddItem += AddedObjects_BeforeAddItem;
        AddedObjects.AddItem += AddedObjects_AddItem;
        AddedObjects.BeforeRemoveItem += AddedObjects_BeforeRemoveItem;
        AddedObjects.RemoveItem += AddedObjects_RemoveItem;
        AddedObjects.Add(Handle, this);

        if (createDefaultObjects)
        {
            AddDefaultObjects();
        }
    }

    /// <summary>
    /// Gets or sets the number of handles generated, this value is saved as an hexadecimal in the drawing variables HandleSeed property.
    /// </summary>
    internal long NumHandles
    {
        get => numHandles;
        set
        {
            DrawingVariables.HandleSeed = value.ToString("X");
            numHandles = value;
        }
    }

    /// <summary>
    /// Gets the list of folders where the drawing support files are present.
    /// </summary>
    /// <remarks>
    /// When shape linetype segments are used, the shape number will be obtained reading the .shp file equivalent to the .shx file,
    /// that file will be looked for in the same folder as the .shx file or one of the document support folders.
    /// </remarks>
    public SupportFolders SupportFolders { get; }

    //// <summary>
    //// Gets or sets if the blocks that represents dimension entities will be created when added to the document.
    //// </summary>
    /// <remarks>
    /// By default, this value is set to false, no dimension blocks will be generated when adding dimension entities to the document.
    /// It will be the responsibility of the program importing the DXF to generate the drawing that represent the dimensions.<br />
    /// When set to true the block that represents the dimension will be generated,
    /// keep in mind that this process is limited and not all options available in the dimension style will be reflected in the final result.<br />
    /// When importing a file if the dimension block is present it will be read, regardless of this value.
    /// If, later, the dimension is modified all updates will be done with the limited dimension drawing capabilities of the library,
    /// in this case, if you want that the new modifications to be reflected when the file is saved again you can set the dimension block to null,
    /// and the program reading the resulting file will regenerate the block with the new modifications.
    /// </remarks>
    public bool BuildDimensionBlocks { get; set; }

    /// <summary>
    /// Gets the document viewport.
    /// </summary>
    /// <remarks>
    /// This is the same as the *Active VPort in the VPorts list, it describes the current viewport.
    /// </remarks>
    public VPort Viewport => VPorts["*Active"];

    /// <summary>
    /// Gets or sets the <see cref="RasterVariables">RasterVariables</see> applied to image entities.
    /// </summary>
    public RasterVariables RasterVariables
    {
        get => rasterVariables;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            if (string.IsNullOrEmpty(value.Handle))
            {
                NumHandles = value.AssignHandle(NumHandles);
            }

            AddedObjects.Add(value.Handle, value);
            rasterVariables = value;
        }
    }

    /// <summary>
    /// Gets or sets the name of the document, once a file is saved or loaded this field is equals the file name without extension.
    /// </summary>
    public List<string> Comments { get; }

    /// <summary>
    /// Gets the DXF <see cref="HeaderVariables">drawing variables</see>.
    /// </summary>
    public HeaderVariables DrawingVariables { get; }

    /// <summary>
    /// Gets or sets the name of the document.
    /// </summary>
    /// <remarks>
    /// When a file is loaded this field is equals the file name without extension.
    /// </remarks>
    public string Name { get; set; }

    /// <summary>
    /// Gets the <see cref="ApplicationRegistries">application registries</see> collection.
    /// </summary>
    public ApplicationRegistries ApplicationRegistries { get; internal set; }

    /// <summary>
    /// Gets the <see cref="Layers">layers</see> collection.
    /// </summary>
    public Layers Layers { get; internal set; }

    /// <summary>
    /// Gets the <see cref="Linetypes">line types</see> collection.
    /// </summary>
    public Linetypes Linetypes { get; internal set; }

    /// <summary>
    /// Gets the <see cref="TextStyles">text styles</see> collection.
    /// </summary>
    public TextStyles TextStyles { get; internal set; }

    /// <summary>
    /// Gets the <see cref="ShapeStyles">shape styles</see> collection.
    /// </summary>
    /// <remarks>
    /// The DXF stores the TextStyles and ShapeStyles in the same table list, here, they are separated since they serve a different role.
    /// Under normal circumstances you should not need to access this list.
    /// </remarks>
    public ShapeStyles ShapeStyles { get; internal set; }

    /// <summary>
    /// Gets the <see cref="DimensionStyles">dimension styles</see> collection.
    /// </summary>
    public DimensionStyles DimensionStyles { get; internal set; }

    /// <summary>
    /// Gets the <see cref="MLineStyles">MLine styles</see> collection.
    /// </summary>
    public MLineStyles MlineStyles { get; internal set; }

    /// <summary>
    /// Gets the <see cref="UCSs">User coordinate systems</see> collection.
    /// </summary>
    public UCSs UCSs { get; internal set; }

    /// <summary>
    /// Gets the <see cref="BlockRecords">block</see> collection.
    /// </summary>
    public BlockRecords Blocks { get; internal set; }

    /// <summary>
    /// Gets the <see cref="ImageDefinitions">image definitions</see> collection.
    /// </summary>
    public ImageDefinitions ImageDefinitions { get; internal set; }

    /// <summary>
    /// Gets the <see cref="UnderlayDgnDefinitions">dgn underlay definitions</see> collection.
    /// </summary>
    public UnderlayDgnDefinitions UnderlayDgnDefinitions { get; internal set; }

    /// <summary>
    /// Gets the <see cref="UnderlayDwfDefinitions">dwf underlay definitions</see> collection.
    /// </summary>
    public UnderlayDwfDefinitions UnderlayDwfDefinitions { get; internal set; }

    /// <summary>
    /// Gets the <see cref="UnderlayPdfDefinitions">pdf underlay definitions</see> collection.
    /// </summary>
    public UnderlayPdfDefinitions UnderlayPdfDefinitions { get; internal set; }

    /// <summary>
    /// Gets the <see cref="Groups">groups</see> collection.
    /// </summary>
    public Groups Groups { get; internal set; }

    /// <summary>
    /// Gets the <see cref="Layouts">layouts</see> collection.
    /// </summary>
    public Layouts Layouts { get; internal set; }

    /// <summary>
    /// Gets the <see cref="VPorts">viewports</see> collection.
    /// </summary>
    public VPorts VPorts { get; internal set; }

    /// <summary>
    /// Gets the <see cref="Views">views</see> collection.
    /// </summary>
    internal Views Views { get; set; }

    /// <summary>
    /// Gets the <see cref="DrawingEntities">entities</see> shortcuts.
    /// </summary>
    public DrawingEntities Entities { get; }

    /// <summary>
    /// Loads a DXF file.
    /// </summary>
    /// <param name="file">File name.</param>
    /// <returns>Returns a DxfDocument. It will return null if the file has not been able to load.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// Loading DXF files prior to AutoCad 2000 is not supported.<br />
    /// The Load method will still raise an exception if they are unable to create the FileStream.<br />
    /// On Debug mode it will raise any exception that might occur during the whole process.
    /// </remarks>
    public static DxfDocument Load(string file)
    {
        return Load(file, new List<string>());
    }

    /// <summary>
    /// Loads a DXF file.
    /// </summary>
    /// <param name="file">File name.</param>
    /// <param name="supportFolders">List of the document support folders.</param>
    /// <returns>Returns a DxfDocument. It will return null if the file has not been able to load.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// Loading DXF files prior to AutoCad 2000 is not supported.<br />
    /// The Load method will still raise an exception if they are unable to create the FileStream.<br />
    /// On Debug mode it will raise any exception that might occur during the whole process.
    /// </remarks>
    public static DxfDocument Load(string file, IEnumerable<string> supportFolders)
    {
        Stream stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);

        FileInfo fileInfo = new(file);
        SupportFolders folders = new(supportFolders) { WorkingFolder = fileInfo.DirectoryName };

        DxfReader dxfReader = new();

#if DEBUG
        DxfDocument document = dxfReader.Read(stream, folders);
        stream.Close();
#else
        DxfDocument document;
        try
        {
            document = dxfReader.Read(stream, folders);
        }
        catch (DxfVersionNotSupportedException)
        {
            throw;
        }
        catch
        {
            return null;
        }
        finally
        {
            stream.Close();
        }
#endif

        document.Name = Path.GetFileNameWithoutExtension(file);
        return document;
    }

    /// <summary>
    /// Loads a DXF file.
    /// </summary>
    /// <param name="stream">Stream.</param>
    /// <returns>Returns a DxfDocument. It will return null if the file has not been able to load.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// Loading DXF files prior to AutoCad 2000 is not supported.<br />
    /// On Debug mode it will raise any exception that might occur during the whole process.<br />
    /// The caller will be responsible for closing the stream.
    /// </remarks>
    public static DxfDocument Load(Stream stream)
    {
        return Load(stream, new List<string>());
    }

    /// <summary>
    /// Loads a DXF file.
    /// </summary>
    /// <param name="stream">Stream.</param>
    /// <param name="supportFolders">List of the document support folders.</param>
    /// <returns>Returns a DxfDocument. It will return null if the file has not been able to load.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// Loading DXF files prior to AutoCad 2000 is not supported.<br />
    /// On Debug mode it will raise any exception that might occur during the whole process.<br />
    /// The caller will be responsible for closing the stream.
    /// </remarks>
    public static DxfDocument Load(Stream stream, IEnumerable<string> supportFolders)
    {
        DxfReader dxfReader = new();

#if DEBUG
        DxfDocument document = dxfReader.Read(stream, new SupportFolders(supportFolders));
#else
        DxfDocument document;
        try
        {
             document = dxfReader.Read(stream, new SupportFolders(supportFolders));
        }
        catch (DxfVersionNotSupportedException)
        {
            throw;
        }
        catch
        {
            return null;
        }
#endif

        return document;
    }

    /// <summary>
    /// Saves the database of the actual DxfDocument to a text DXF file.
    /// </summary>
    /// <param name="file">File name.</param>
    /// <returns>Return true if the file has been successfully save, false otherwise.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// If the file already exists it will be overwritten.<br />
    /// The Save method will still raise an exception if they are unable to create the FileStream.<br />
    /// On Debug mode they will raise any exception that might occur during the whole process.
    /// </remarks>
    public bool Save(string file)
    {
        return Save(file, false);
    }

    /// <summary>
    /// Saves the database of the actual DxfDocument to a DXF file.
    /// </summary>
    /// <param name="file">File name.</param>
    /// <param name="isBinary">Defines if the file will be saved as binary.</param>
    /// <returns>Returns true if the file has been successfully saved, false otherwise.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// If the file already exists it will be overwritten.<br />
    /// The Save method will still raise an exception if they are unable to create the FileStream.<br />
    /// On Debug mode they will raise any exception that might occur during the whole process.
    /// </remarks>
    public bool Save(string file, bool isBinary)
    {
        FileInfo fileInfo = new(file);
        Name = Path.GetFileNameWithoutExtension(fileInfo.FullName);
        DxfWriter dxfWriter = new();

        Stream stream = File.Create(file);

        string workingFolder = fileInfo.DirectoryName;
        if (!string.IsNullOrEmpty(workingFolder))
        {
            SupportFolders.WorkingFolder = workingFolder;
        }

#if DEBUG
        dxfWriter.Write(stream, this, isBinary);
        stream.Close();
#else
        try
        {
            dxfWriter.Write(stream, this, isBinary);
        }
        catch (DxfVersionNotSupportedException)
        {
            throw;
        }
        catch
        {
            return false;
        }
        finally
        {
            stream.Close();
        }
#endif

        return true;
    }

    /// <summary>
    /// Saves the database of the actual DxfDocument to a text stream.
    /// </summary>
    /// <param name="stream">Stream.</param>
    /// <returns>Return true if the stream has been successfully saved, false otherwise.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// On Debug mode it will raise any exception that might occur during the whole process.<br />
    /// The caller will be responsible for closing the stream.
    /// </remarks>
    public bool Save(Stream stream)
    {
        return Save(stream, false);
    }

    /// <summary>
    /// Saves the database of the actual DxfDocument to a stream.
    /// </summary>
    /// <param name="stream">Stream.</param>
    /// <param name="isBinary">Defines if the file will be saved as binary.</param>
    /// <returns>Return true if the stream has been successfully saved, false otherwise.</returns>
    /// <exception cref="DxfVersionNotSupportedException"></exception>
    /// <remarks>
    /// On Debug mode it will raise any exception that might occur during the whole process.<br />
    /// The caller will be responsible for closing the stream.
    /// </remarks>
    public bool Save(Stream stream, bool isBinary)
    {
        DxfWriter dxfWriter = new();

#if DEBUG
        dxfWriter.Write(stream, this, isBinary);
#else
        try
        {
            dxfWriter.Write(stream, this, isBinary);
        }
        catch (DxfVersionNotSupportedException)
        {
            throw;
        }
        catch
        {
            return false;
        }
#endif

        return true;
    }

    /// <summary>
    /// Checks the AutoCAD DXF file database version.
    /// </summary>
    /// <param name="file">File name.</param>
    /// <returns>String that represents the DXF file version.</returns>
    public static DxfVersion CheckDxfFileVersion(string file)
    {
        return CheckDxfFileVersion(file, out bool _);
    }

    /// <summary>
    /// Checks the AutoCAD DXF file database version.
    /// </summary>
    /// <param name="file">File name.</param>
    /// <param name="isBinary">Returns true if the DXF is a binary file.</param>
    /// <returns>String that represents the DXF file version.</returns>
    public static DxfVersion CheckDxfFileVersion(string file, out bool isBinary)
    {
        Stream stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        DxfVersion version = CheckDxfFileVersion(stream, out isBinary);
        stream.Close();
        return version;
    }

    /// <summary>
    /// Checks the AutoCAD DXF file database version.
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <returns>String that represents the DXF file version.</returns>
    /// <remarks>The caller will be responsible for closing the stream.</remarks>
    public static DxfVersion CheckDxfFileVersion(Stream stream)
    {
        return CheckDxfFileVersion(stream, out bool _);
    }

    /// <summary>
    /// Checks the AutoCAD DXF file database version.
    /// </summary>
    /// <param name="stream">Stream</param>
    /// <param name="isBinary">Returns true if the DXF is a binary file.</param>
    /// <returns>String that represents the DXF file version.</returns>
    /// <remarks>The caller will be responsible for closing the stream.</remarks>
    public static DxfVersion CheckDxfFileVersion(Stream stream, out bool isBinary)
    {
        string value;
        isBinary = false;

        try
        {
            value = DxfReader.CheckHeaderVariable(stream, HeaderVariableCode.AcadVer, out isBinary);
        }
        catch
        {
            return DxfVersion.Unknown;
        }

        return StringEnum<DxfVersion>.Parse(value, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gets a DXF object by its handle.
    /// </summary>
    /// <param name="objectHandle">DxfObject handle.</param>
    /// <returns>The DxfObject that has the provided handle, null otherwise.</returns>
    public DxfObject GetObjectByHandle(string objectHandle)
    {
        if (string.IsNullOrEmpty(objectHandle))
        {
            return null;
        }

        AddedObjects.TryGetValue(objectHandle, out DxfObject o);
        return o;
    }

    internal void AddEntityToDocument(EntityObject entity, bool assignHandle)
    {
        // null entities are not allowed
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }

        // assign a handle
        if (assignHandle || string.IsNullOrEmpty(entity.Handle))
        {
            NumHandles = entity.AssignHandle(NumHandles);
        }

        // the entities that are part of a block do not belong to any of the entities lists but to the block definition.
        switch (entity.Type)
        {
            case EntityType.Arc:
                break;
            case EntityType.Circle:
                break;
            case EntityType.Dimension:
                Dimension dim = (Dimension)entity;
                dim.Style = DimensionStyles.Add(dim.Style, assignHandle);
                DimensionStyles.References[dim.Style.Name].Add(dim);
                AddDimensionStyleOverridesReferencedDxfObjects(dim, dim.StyleOverrides, assignHandle);
                if (BuildDimensionBlocks)
                {
                    Block dimBlock = DimensionBlock.Build(dim, "DimBlock");
                    dimBlock.SetName("*D" + ++DimensionBlocksIndex, false);
                    dim.Block = Blocks.Add(dimBlock);
                    Blocks.References[dimBlock.Name].Add(dim);
                }
                else if (dim.Block != null)
                {
                    if (!Blocks.Contains(dim.Block) ||
                        !dim.Block.Name.StartsWith("*D", StringComparison.InvariantCultureIgnoreCase))
                    {
                        // if a block is not present or have a wrong name give it a proper name
                        dim.Block.SetName("*D" + ++DimensionBlocksIndex, false);
                    }

                    //dim.Block.SetName("*D" + ++this.DimensionBlocksIndex, false);
                    dim.Block = Blocks.Add(dim.Block);
                    Blocks.References[dim.Block.Name].Add(dim);
                }

                dim.DimensionStyleChanged += Dimension_DimStyleChanged;
                dim.DimensionBlockChanged += Dimension_DimBlockChanged;
                dim.DimensionStyleOverrideAdded += Dimension_DimStyleOverrideAdded;
                dim.DimensionStyleOverrideRemoved += Dimension_DimStyleOverrideRemoved;
                break;
            case EntityType.Leader:
                Leader leader = (Leader)entity;
                leader.Style = DimensionStyles.Add(leader.Style, assignHandle);
                DimensionStyles.References[leader.Style.Name].Add(leader);
                leader.LeaderStyleChanged += Leader_DimStyleChanged;
                AddDimensionStyleOverridesReferencedDxfObjects(leader, leader.StyleOverrides, assignHandle);
                leader.DimensionStyleOverrideAdded += Leader_DimStyleOverrideAdded;
                leader.DimensionStyleOverrideRemoved += Leader_DimStyleOverrideRemoved;
                leader.AnnotationAdded += Leader_AnnotationAdded;
                leader.AnnotationRemoved += Leader_AnnotationRemoved;
                break;
            case EntityType.Tolerance:
                Tolerance tol = (Tolerance)entity;
                tol.Style = DimensionStyles.Add(tol.Style, assignHandle);
                DimensionStyles.References[tol.Style.Name].Add(tol);
                tol.ToleranceStyleChanged += Tolerance_DimStyleChanged;
                break;
            case EntityType.Ellipse:
                break;
            case EntityType.Face3D:
                break;
            case EntityType.Hatch:
                Hatch hatch = (Hatch)entity;
                hatch.HatchBoundaryPathAdded += Hatch_BoundaryPathAdded;
                hatch.HatchBoundaryPathRemoved += Hatch_BoundaryPathRemoved;
                break;
            case EntityType.Insert:
                Insert insert = (Insert)entity;
                insert.Block = Blocks.Add(insert.Block, assignHandle);
                Blocks.References[insert.Block.Name].Add(insert);
                //DrawingUnits insUnits = this.DrawingVariables.InsUnits;
                //double docScale = UnitHelper.ConversionFactor(insert.Block.Record.Units, insUnits);
                foreach (Attribute attribute in insert.Attributes)
                {
                    //if (assignHandle && attribute.Definition != null)
                    //{
                    //    attribute.Height = docScale * attribute.Definition.Height;
                    //    attribute.Position = docScale * attribute.Definition.Position + insert.Position - insert.Block.Origin;
                    //}

                    attribute.Layer = Layers.Add(attribute.Layer, assignHandle);
                    Layers.References[attribute.Layer.Name].Add(attribute);
                    attribute.LayerChanged += Entity_LayerChanged;

                    attribute.Linetype = Linetypes.Add(attribute.Linetype, assignHandle);
                    Linetypes.References[attribute.Linetype.Name].Add(attribute);
                    attribute.LinetypeChanged += Entity_LinetypeChanged;

                    attribute.Style = TextStyles.Add(attribute.Style, assignHandle);
                    TextStyles.References[attribute.Style.Name].Add(attribute);
                    attribute.TextStyleChanged += Entity_TextStyleChanged;
                }

                insert.AttributeAdded += Insert_AttributeAdded;
                insert.AttributeRemoved += Insert_AttributeRemoved;
                //insert.BlockChanged += this.Insert_BlockChanged;
                break;
            case EntityType.Line:
                break;
            case EntityType.Shape:
                Shape shape = (Shape)entity;
                shape.Style = ShapeStyles.Add(shape.Style, assignHandle);
                ShapeStyles.References[shape.Style.Name].Add(shape);
                //TODO: shape names and indexes, require check to external SHX file
                //if (!shape.Style.ContainsShapeName(shape.Name))
                //{
                //    throw new ArgumentException("The shape name " + shape.Name + " is not defined in the associated shape style " + shape.Style.Name + ".");
                //}
                shape.StyleChanged += Shape_StyleChanged;
                break;
            case EntityType.Point:
                break;
            case EntityType.PolyfaceMesh:
                PolyfaceMesh mesh = (PolyfaceMesh)entity;
                foreach (PolyfaceMeshFace face in mesh.Faces)
                {
                    if (face.Layer != null)
                    {
                        face.Layer = Layers.Add(face.Layer, assignHandle);
                        Layers.References[face.Layer.Name].Add(mesh);
                    }
                }

                mesh.PolyfaceMeshFaceLayerChanged += Entity_LayerChanged;
                break;
            case EntityType.PolygonMesh:
                break;
            case EntityType.Polyline2D:
                break;
            case EntityType.Polyline3D:
                break;
            case EntityType.Solid:
                break;
            case EntityType.Spline:
                break;
            case EntityType.Trace:
                break;
            case EntityType.Mesh:
                break;
            case EntityType.Text:
                Text text = (Text)entity;
                text.Style = TextStyles.Add(text.Style, assignHandle);
                TextStyles.References[text.Style.Name].Add(text);
                text.TextStyleChanged += Entity_TextStyleChanged;
                break;
            case EntityType.MText:
                MText mText = (MText)entity;
                mText.Style = TextStyles.Add(mText.Style, assignHandle);
                TextStyles.References[mText.Style.Name].Add(mText);
                mText.TextStyleChanged += Entity_TextStyleChanged;
                break;
            case EntityType.Image:
                Image image = (Image)entity;
                image.Definition = ImageDefinitions.Add(image.Definition, assignHandle);
                ImageDefinitions.References[image.Definition.Name].Add(image);
                image.ImageDefinitionChanged += Image_ImageDefinitionChanged;
                break;
            case EntityType.MLine:
                MLine mline = (MLine)entity;
                mline.Style = MlineStyles.Add(mline.Style, assignHandle);
                MlineStyles.References[mline.Style.Name].Add(mline);
                mline.MLineStyleChanged += MLine_MLineStyleChanged;
                break;
            case EntityType.Ray:
                break;
            case EntityType.XLine:
                break;
            case EntityType.Underlay:
                Underlay underlay = (Underlay)entity;
                switch (underlay.Definition.Type)
                {
                    case UnderlayType.DGN:
                        underlay.Definition =
                            UnderlayDgnDefinitions.Add((UnderlayDgnDefinition)underlay.Definition, assignHandle);
                        UnderlayDgnDefinitions.References[underlay.Definition.Name].Add(underlay);
                        break;
                    case UnderlayType.DWF:
                        underlay.Definition =
                            UnderlayDwfDefinitions.Add((UnderlayDwfDefinition)underlay.Definition, assignHandle);
                        UnderlayDwfDefinitions.References[underlay.Definition.Name].Add(underlay);
                        break;
                    case UnderlayType.PDF:
                        underlay.Definition =
                            UnderlayPdfDefinitions.Add((UnderlayPdfDefinition)underlay.Definition, assignHandle);
                        UnderlayPdfDefinitions.References[underlay.Definition.Name].Add(underlay);
                        break;
                }

                underlay.UnderlayDefinitionChanged += Underlay_UnderlayDefinitionChanged;
                break;
            case EntityType.Wipeout:
                break;
            case EntityType.Viewport:
                Viewport viewport = (Viewport)entity;
                for (int i = 0; i < viewport.FrozenLayers.Count; i++)
                {
                    viewport.FrozenLayers[i] = Layers.Add(viewport.FrozenLayers[i], assignHandle);
                }

                viewport.ClippingBoundaryAdded += Viewport_ClippingBoundaryAdded;
                viewport.ClippingBoundaryRemoved += Viewport_ClippingBoundaryRemoved;
                break;
            default:
                throw new ArgumentException("The entity " + entity.Type + " is not implemented or unknown.");
        }

        entity.Layer = Layers.Add(entity.Layer, assignHandle);
        Layers.References[entity.Layer.Name].Add(entity);

        entity.Linetype = Linetypes.Add(entity.Linetype, assignHandle);
        Linetypes.References[entity.Linetype.Name].Add(entity);

        AddedObjects.Add(entity.Handle, entity);

        entity.LayerChanged += Entity_LayerChanged;
        entity.LinetypeChanged += Entity_LinetypeChanged;
    }

    internal void AddAttributeDefinitionToDocument(AttributeDefinition attDef, bool assignHandle)
    {
        // null entities are not allowed
        if (attDef == null)
        {
            throw new ArgumentNullException(nameof(attDef));
        }

        // assign a handle
        if (assignHandle || string.IsNullOrEmpty(attDef.Handle))
        {
            NumHandles = attDef.AssignHandle(NumHandles);
        }

        attDef.Style = TextStyles.Add(attDef.Style, assignHandle);
        TextStyles.References[attDef.Style.Name].Add(attDef);
        attDef.TextStyleChange += Entity_TextStyleChanged;

        attDef.Layer = Layers.Add(attDef.Layer, assignHandle);
        Layers.References[attDef.Layer.Name].Add(attDef);

        attDef.Linetype = Linetypes.Add(attDef.Linetype, assignHandle);
        Linetypes.References[attDef.Linetype.Name].Add(attDef);

        AddedObjects.Add(attDef.Handle, attDef);

        attDef.LayerChanged += Entity_LayerChanged;
        attDef.LinetypeChanged += Entity_LinetypeChanged;
    }

    internal bool RemoveEntityFromDocument(EntityObject entity)
    {
        // the entities that are part of a block do not belong to any of the entities lists but to the block definition
        // and they will not be removed from the drawing database
        switch (entity.Type)
        {
            case EntityType.Arc:
                break;
            case EntityType.Circle:
                break;
            case EntityType.Dimension:
                Dimension dim = (Dimension)entity;
                if (dim.Block != null)
                {
                    Blocks.References[dim.Block.Name].Remove(entity);
                    dim.Block = null;
                }

                dim.DimensionBlockChanged -= Dimension_DimBlockChanged;
                DimensionStyles.References[dim.Style.Name].Remove(entity);
                dim.DimensionStyleChanged -= Dimension_DimStyleChanged;

                RemoveDimensionStyleOverridesReferencedDxfObjects(dim, dim.StyleOverrides);
                dim.DimensionStyleOverrideAdded -= Dimension_DimStyleOverrideAdded;
                dim.DimensionStyleOverrideRemoved -= Dimension_DimStyleOverrideRemoved;
                break;
            case EntityType.Leader:
                Leader leader = (Leader)entity;
                DimensionStyles.References[leader.Style.Name].Remove(entity);
                leader.LeaderStyleChanged -= Leader_DimStyleChanged;
                if (leader.Annotation != null)
                {
                    leader.Annotation.RemoveReactor(leader);
                    Entities.Remove(leader.Annotation);
                }

                RemoveDimensionStyleOverridesReferencedDxfObjects(leader, leader.StyleOverrides);
                leader.DimensionStyleOverrideAdded -= Leader_DimStyleOverrideAdded;
                leader.DimensionStyleOverrideRemoved -= Leader_DimStyleOverrideRemoved;
                leader.AnnotationAdded -= Leader_AnnotationAdded;
                leader.AnnotationRemoved -= Leader_AnnotationRemoved;
                break;
            case EntityType.Tolerance:
                Tolerance tolerance = (Tolerance)entity;
                DimensionStyles.References[tolerance.Style.Name].Remove(entity);
                tolerance.ToleranceStyleChanged -= Tolerance_DimStyleChanged;
                break;
            case EntityType.Ellipse:
                break;
            case EntityType.Face3D:
                break;
            case EntityType.Spline:
                break;
            case EntityType.Hatch:
                Hatch hatch = (Hatch)entity;
                hatch.UnLinkBoundary(); // remove reactors, the entities that made the hatch boundary will not be automatically deleted
                hatch.HatchBoundaryPathAdded -= Hatch_BoundaryPathAdded;
                hatch.HatchBoundaryPathRemoved -= Hatch_BoundaryPathRemoved;
                break;
            case EntityType.Insert:
                Insert insert = (Insert)entity;
                Blocks.References[insert.Block.Name].Remove(entity);
                foreach (Attribute att in insert.Attributes)
                {
                    Layers.References[att.Layer.Name].Remove(att);
                    att.LayerChanged -= Entity_LayerChanged;
                    Linetypes.References[att.Linetype.Name].Remove(att);
                    att.LinetypeChanged -= Entity_LinetypeChanged;
                    TextStyles.References[att.Style.Name].Remove(att);
                    att.TextStyleChanged -= Entity_TextStyleChanged;
                }

                insert.AttributeAdded -= Insert_AttributeAdded;
                insert.AttributeRemoved -= Insert_AttributeRemoved;
                //insert.BlockChanged -= this.Insert_BlockChanged;
                break;
            case EntityType.Line:
                break;
            case EntityType.Shape:
                Shape shape = (Shape)entity;
                ShapeStyles.References[shape.Style.Name].Remove(entity);
                shape.StyleChanged -= Shape_StyleChanged;
                break;
            case EntityType.Point:
                break;
            case EntityType.PolyfaceMesh:
                PolyfaceMesh mesh = (PolyfaceMesh)entity;
                foreach (PolyfaceMeshFace face in mesh.Faces)
                {
                    Layers.References[face.Layer.Name].Remove(mesh);
                }

                mesh.PolyfaceMeshFaceLayerChanged -= Entity_LayerChanged;
                break;
            case EntityType.PolygonMesh:
                break;
            case EntityType.Polyline2D:
                break;
            case EntityType.Polyline3D:
                break;
            case EntityType.Solid:
                break;
            case EntityType.Trace:
                break;
            case EntityType.Mesh:
                break;
            case EntityType.Text:
                Text text = (Text)entity;
                TextStyles.References[text.Style.Name].Remove(entity);
                text.TextStyleChanged -= Entity_TextStyleChanged;
                break;
            case EntityType.MText:
                MText mText = (MText)entity;
                TextStyles.References[mText.Style.Name].Remove(entity);
                mText.TextStyleChanged -= Entity_TextStyleChanged;
                break;
            case EntityType.Image:
                Image image = (Image)entity;
                ImageDefinitions.References[image.Definition.Name].Remove(image);
                image.ImageDefinitionChanged -= Image_ImageDefinitionChanged;
                break;
            case EntityType.MLine:
                MLine mline = (MLine)entity;
                MlineStyles.References[mline.Style.Name].Remove(entity);
                mline.MLineStyleChanged -= MLine_MLineStyleChanged;
                break;
            case EntityType.Ray:
                break;
            case EntityType.XLine:
                break;
            case EntityType.Underlay:
                Underlay underlay = (Underlay)entity;
                switch (underlay.Definition.Type)
                {
                    case UnderlayType.DGN:
                        UnderlayDgnDefinitions.References[underlay.Definition.Name].Remove(underlay);
                        break;
                    case UnderlayType.DWF:
                        UnderlayDwfDefinitions.References[underlay.Definition.Name].Remove(underlay);
                        break;
                    case UnderlayType.PDF:
                        UnderlayPdfDefinitions.References[underlay.Definition.Name].Remove(underlay);
                        break;
                }

                underlay.UnderlayDefinitionChanged -= Underlay_UnderlayDefinitionChanged;
                break;
            case EntityType.Wipeout:
                break;
            case EntityType.Viewport:
                Viewport viewport = (Viewport)entity;
                // delete the viewport boundary entity in case there is one
                if (viewport.ClippingBoundary != null)
                {
                    viewport.ClippingBoundary.RemoveReactor(viewport);
                    Entities.Remove(viewport.ClippingBoundary);
                }

                viewport.ClippingBoundaryAdded -= Viewport_ClippingBoundaryAdded;
                viewport.ClippingBoundaryRemoved -= Viewport_ClippingBoundaryRemoved;

                break;
            default:
                throw new ArgumentException("The entity " + entity.Type + " is not implemented or unknown");
        }

        Layers.References[entity.Layer.Name].Remove(entity);
        Linetypes.References[entity.Linetype.Name].Remove(entity);
        AddedObjects.Remove(entity.Handle);

        entity.LayerChanged -= Entity_LayerChanged;
        entity.LinetypeChanged -= Entity_LinetypeChanged;

        entity.Handle = null;
        entity.Owner = null;

        return true;
    }

    internal bool RemoveAttributeDefinitionFromDocument(AttributeDefinition attDef)
    {
        TextStyles.References[attDef.Style.Name].Remove(attDef);
        attDef.TextStyleChange -= Entity_TextStyleChanged;

        Layers.References[attDef.Layer.Name].Remove(attDef);
        Linetypes.References[attDef.Linetype.Name].Remove(attDef);
        AddedObjects.Remove(attDef.Handle);

        attDef.LayerChanged -= Entity_LayerChanged;
        attDef.LinetypeChanged -= Entity_LinetypeChanged;

        attDef.Handle = null;
        attDef.Owner = null;

        return true;
    }

    private void AddDimensionStyleOverridesReferencedDxfObjects(EntityObject entity,
        DimensionStyleOverrideDictionary overrides, bool assignHandle)
    {
        // add the style override referenced DxfObjects

        // add referenced text style
        if (overrides.TryGetValue(DimensionStyleOverrideType.TextStyle, out DimensionStyleOverride styleOverride))
        {
            TextStyle txtStyle = (TextStyle)styleOverride.Value;
            overrides[styleOverride.Type] =
                new DimensionStyleOverride(styleOverride.Type, TextStyles.Add(txtStyle, assignHandle));
            TextStyles.References[txtStyle.Name].Add(entity);
        }

        // add referenced blocks
        if (overrides.TryGetValue(DimensionStyleOverrideType.LeaderArrow, out styleOverride))
        {
            Block block = (Block)styleOverride.Value;
            if (block != null)
            {
                overrides[styleOverride.Type] =
                    new DimensionStyleOverride(styleOverride.Type, Blocks.Add(block, assignHandle));
                Blocks.References[block.Name].Add(entity);
            }
        }

        if (overrides.TryGetValue(DimensionStyleOverrideType.DimArrow1, out styleOverride))
        {
            Block block = (Block)styleOverride.Value;
            if (block != null)
            {
                overrides[styleOverride.Type] =
                    new DimensionStyleOverride(styleOverride.Type, Blocks.Add(block, assignHandle));
                Blocks.References[block.Name].Add(entity);
            }
        }

        if (overrides.TryGetValue(DimensionStyleOverrideType.DimArrow2, out styleOverride))
        {
            Block block = (Block)styleOverride.Value;
            if (block != null)
            {
                overrides[styleOverride.Type] =
                    new DimensionStyleOverride(styleOverride.Type, Blocks.Add(block, assignHandle));
                Blocks.References[block.Name].Add(entity);
            }
        }

        // add referenced line types
        if (overrides.TryGetValue(DimensionStyleOverrideType.DimLineLinetype, out styleOverride))
        {
            Linetype linetype = (Linetype)styleOverride.Value;
            overrides[styleOverride.Type] =
                new DimensionStyleOverride(styleOverride.Type, Linetypes.Add(linetype, assignHandle));
            Linetypes.References[linetype.Name].Add(entity);
        }

        if (overrides.TryGetValue(DimensionStyleOverrideType.ExtLine1Linetype, out styleOverride))
        {
            Linetype linetype = (Linetype)styleOverride.Value;
            overrides[styleOverride.Type] =
                new DimensionStyleOverride(styleOverride.Type, Linetypes.Add(linetype, assignHandle));
            Linetypes.References[linetype.Name].Add(entity);
        }

        if (overrides.TryGetValue(DimensionStyleOverrideType.ExtLine2Linetype, out styleOverride))
        {
            Linetype linetype = (Linetype)styleOverride.Value;
            overrides[styleOverride.Type] =
                new DimensionStyleOverride(styleOverride.Type, Linetypes.Add(linetype, assignHandle));
            Linetypes.References[linetype.Name].Add(entity);
        }
    }

    private void RemoveDimensionStyleOverridesReferencedDxfObjects(EntityObject entity,
        DimensionStyleOverrideDictionary overrides)
    {
        // remove the style override referenced DxfObjects
        DimensionStyleOverride styleOverride;

        // remove referenced text style
        overrides.TryGetValue(DimensionStyleOverrideType.TextStyle, out styleOverride);
        if (styleOverride != null)
        {
            TextStyle txtStyle = (TextStyle)styleOverride.Value;
            TextStyles.References[txtStyle.Name].Remove(entity);
        }

        // remove referenced blocks
        overrides.TryGetValue(DimensionStyleOverrideType.LeaderArrow, out styleOverride);
        if (styleOverride != null)
        {
            Block block = (Block)styleOverride.Value;
            if (block != null)
            {
                Blocks.References[block.Name].Remove(entity);
            }
        }

        overrides.TryGetValue(DimensionStyleOverrideType.DimArrow1, out styleOverride);
        if (styleOverride != null)
        {
            Block block = (Block)styleOverride.Value;
            if (block != null)
            {
                Blocks.References[block.Name].Remove(entity);
            }
        }

        overrides.TryGetValue(DimensionStyleOverrideType.DimArrow2, out styleOverride);
        if (styleOverride != null)
        {
            Block block = (Block)styleOverride.Value;
            if (block != null)
            {
                Blocks.References[block.Name].Remove(entity);
            }
        }

        // remove referenced line types
        overrides.TryGetValue(DimensionStyleOverrideType.DimLineLinetype, out styleOverride);
        if (styleOverride != null)
        {
            Linetype linetype = (Linetype)styleOverride.Value;
            Linetypes.References[linetype.Name].Remove(entity);
        }

        overrides.TryGetValue(DimensionStyleOverrideType.ExtLine1Linetype, out styleOverride);
        if (styleOverride != null)
        {
            Linetype linetype = (Linetype)styleOverride.Value;
            Linetypes.References[linetype.Name].Remove(entity);
        }

        overrides.TryGetValue(DimensionStyleOverrideType.ExtLine2Linetype, out styleOverride);
        if (styleOverride != null)
        {
            Linetype linetype = (Linetype)styleOverride.Value;
            Linetypes.References[linetype.Name].Remove(entity);
        }
    }

    private void AddDefaultObjects()
    {
        // collections
        VPorts = new VPorts(this);
        Views = new Views(this);
        ApplicationRegistries = new ApplicationRegistries(this);
        Layers = new Layers(this);
        Linetypes = new Linetypes(this);
        TextStyles = new TextStyles(this);
        ShapeStyles = new ShapeStyles(this);
        DimensionStyles = new DimensionStyles(this);
        MlineStyles = new MLineStyles(this);
        UCSs = new UCSs(this);
        Blocks = new BlockRecords(this);
        ImageDefinitions = new ImageDefinitions(this);
        UnderlayDgnDefinitions = new UnderlayDgnDefinitions(this);
        UnderlayDwfDefinitions = new UnderlayDwfDefinitions(this);
        UnderlayPdfDefinitions = new UnderlayPdfDefinitions(this);
        Groups = new Groups(this);
        Layouts = new Layouts(this);

        //add default viewport (the active viewport is automatically added when the collection is created, is the only one supported)
        //this.vports.Add(VPort.Active);

        //add default layer
        Layers.Add(Layer.Default);

        // add default line types
        Linetypes.Add(Linetype.ByLayer);
        Linetypes.Add(Linetype.ByBlock);
        Linetypes.Add(Linetype.Continuous);

        // add default text style
        TextStyles.Add(TextStyle.Default);

        // add default application registry
        ApplicationRegistries.Add(ApplicationRegistry.Default);

        // add default dimension style
        DimensionStyles.Add(DimensionStyle.Default);

        // add default MLine style
        MlineStyles.Add(MLineStyle.Default);

        // add ModelSpace layout
        Layouts.Add(Layout.ModelSpace);

        // raster variables
        RasterVariables = new RasterVariables(this);
    }

    private void MLine_MLineStyleChanged(MLine sender, TableObjectChangedEventArgs<MLineStyle> e)
    {
        MlineStyles.References[e.OldValue.Name].Remove(sender);

        e.NewValue = MlineStyles.Add(e.NewValue);
        MlineStyles.References[e.NewValue.Name].Add(sender);
    }

    private void Dimension_DimStyleChanged(Dimension sender, TableObjectChangedEventArgs<DimensionStyle> e)
    {
        DimensionStyles.References[e.OldValue.Name].Remove(sender);

        e.NewValue = DimensionStyles.Add(e.NewValue);
        DimensionStyles.References[e.NewValue.Name].Add(sender);
    }

    private void Dimension_DimBlockChanged(Dimension sender, TableObjectChangedEventArgs<Block> e)
    {
        if (e.OldValue != null)
        {
            Blocks.References[e.OldValue.Name].Remove(sender);
            Blocks.Remove(e.OldValue);
        }

        if (e.NewValue != null)
        {
            if (!e.NewValue.Name.StartsWith("*D")) e.NewValue.SetName("*D" + ++DimensionBlocksIndex, false);
            e.NewValue = Blocks.Add(e.NewValue);
            Blocks.References[e.NewValue.Name].Add(sender);
        }
    }

    private void Dimension_DimStyleOverrideAdded(Dimension sender, DimensionStyleOverrideChangeEventArgs e)
    {
        switch (e.Item.Type)
        {
            case DimensionStyleOverrideType.DimLineLinetype:
            case DimensionStyleOverrideType.ExtLine1Linetype:
            case DimensionStyleOverrideType.ExtLine2Linetype:
                Linetype linetype = (Linetype)e.Item.Value;
                sender.StyleOverrides[e.Item.Type] = new DimensionStyleOverride(e.Item.Type, Linetypes.Add(linetype));
                Linetypes.References[linetype.Name].Add(sender);
                break;
            case DimensionStyleOverrideType.LeaderArrow:
            case DimensionStyleOverrideType.DimArrow1:
            case DimensionStyleOverrideType.DimArrow2:
                Block block = (Block)e.Item.Value;
                if (block == null)
                    return; // the block might be defined as null to indicate that the default arrowhead will be used
                sender.StyleOverrides[e.Item.Type] = new DimensionStyleOverride(e.Item.Type, Blocks.Add(block));
                Blocks.References[block.Name].Add(sender);
                break;
            case DimensionStyleOverrideType.TextStyle:
                TextStyle style = (TextStyle)e.Item.Value;
                sender.StyleOverrides[e.Item.Type] = new DimensionStyleOverride(e.Item.Type, TextStyles.Add(style));
                TextStyles.References[style.Name].Add(sender);
                break;
        }
    }

    private void Dimension_DimStyleOverrideRemoved(Dimension sender, DimensionStyleOverrideChangeEventArgs e)
    {
        switch (e.Item.Type)
        {
            case DimensionStyleOverrideType.DimLineLinetype:
            case DimensionStyleOverrideType.ExtLine1Linetype:
            case DimensionStyleOverrideType.ExtLine2Linetype:
                Linetype linetype = (Linetype)e.Item.Value;
                Linetypes.References[linetype.Name].Remove(sender);
                break;
            case DimensionStyleOverrideType.LeaderArrow:
            case DimensionStyleOverrideType.DimArrow1:
            case DimensionStyleOverrideType.DimArrow2:
                Block block = (Block)e.Item.Value;
                if (block == null)
                    return; // the block might be defined as null to indicate that the default arrowhead will be used
                Blocks.References[block.Name].Remove(sender);
                break;
            case DimensionStyleOverrideType.TextStyle:
                TextStyle style = (TextStyle)e.Item.Value;
                TextStyles.References[style.Name].Remove(sender);
                break;
        }
    }

    private void Leader_DimStyleChanged(Leader sender, TableObjectChangedEventArgs<DimensionStyle> e)
    {
        DimensionStyles.References[e.OldValue.Name].Remove(sender);

        e.NewValue = DimensionStyles.Add(e.NewValue);
        DimensionStyles.References[e.NewValue.Name].Add(sender);
    }

    private void Leader_DimStyleOverrideAdded(Leader sender, DimensionStyleOverrideChangeEventArgs e)
    {
        switch (e.Item.Type)
        {
            case DimensionStyleOverrideType.DimLineLinetype:
            case DimensionStyleOverrideType.ExtLine1Linetype:
            case DimensionStyleOverrideType.ExtLine2Linetype:
                Linetype linetype = (Linetype)e.Item.Value;
                sender.StyleOverrides[e.Item.Type] = new DimensionStyleOverride(e.Item.Type, Linetypes.Add(linetype));
                Linetypes.References[linetype.Name].Add(sender);
                break;
            case DimensionStyleOverrideType.LeaderArrow:
            case DimensionStyleOverrideType.DimArrow1:
            case DimensionStyleOverrideType.DimArrow2:
                Block block = (Block)e.Item.Value;
                if (block == null)
                {
                    // the block might be defined as null to indicate that the default arrowhead will be used
                    return;
                }

                sender.StyleOverrides[e.Item.Type] = new DimensionStyleOverride(e.Item.Type, Blocks.Add(block));
                Blocks.References[block.Name].Add(sender);
                break;
            case DimensionStyleOverrideType.TextStyle:
                TextStyle style = (TextStyle)e.Item.Value;
                sender.StyleOverrides[e.Item.Type] = new DimensionStyleOverride(e.Item.Type, TextStyles.Add(style));
                TextStyles.References[style.Name].Add(sender);
                break;
        }
    }

    private void Leader_DimStyleOverrideRemoved(Leader sender, DimensionStyleOverrideChangeEventArgs e)
    {
        switch (e.Item.Type)
        {
            case DimensionStyleOverrideType.DimLineLinetype:
            case DimensionStyleOverrideType.ExtLine1Linetype:
            case DimensionStyleOverrideType.ExtLine2Linetype:
                Linetype linetype = (Linetype)e.Item.Value;
                Linetypes.References[linetype.Name].Remove(sender);
                break;
            case DimensionStyleOverrideType.LeaderArrow:
            case DimensionStyleOverrideType.DimArrow1:
            case DimensionStyleOverrideType.DimArrow2:
                Block block = (Block)e.Item.Value;
                if (block == null)
                    return; // the block might be defined as null to indicate that the default arrowhead will be used
                Blocks.References[block.Name].Remove(sender);
                break;
            case DimensionStyleOverrideType.TextStyle:
                TextStyle style = (TextStyle)e.Item.Value;
                TextStyles.References[style.Name].Remove(sender);
                break;
        }
    }

    private void Leader_AnnotationAdded(Leader sender, EntityChangeEventArgs e)
    {
        Layout layout = sender.Owner.Record.Layout;
        // the viewport belongs to a layout
        if (e.Item.Owner != null)
        {
            // the viewport clipping boundary and its entities must belong to the same document or block
            if (!ReferenceEquals(e.Item.Owner.Record.Layout, layout))
                throw new ArgumentException(
                    "The leader annotation entity and the Leader entity must belong to the same layout and document. Clone it instead.");
            // there is no need to do anything else we will not add the same entity twice
        }
        else
        {
            // we will add the new entity to the same document and layout of the hatch
            Blocks[layout.AssociatedBlock.Name].Entities.Add(e.Item);
        }
    }

    private void Leader_AnnotationRemoved(Leader sender, EntityChangeEventArgs e)
    {
        Entities.Remove(e.Item);
    }

    private void Tolerance_DimStyleChanged(Tolerance sender, TableObjectChangedEventArgs<DimensionStyle> e)
    {
        if (e.OldValue != null)
        {
            DimensionStyles.References[e.OldValue.Name].Remove(sender);
        }

        if (e.NewValue == null)
        {
            return;
        }

        e.NewValue = DimensionStyles.Add(e.NewValue);
        DimensionStyles.References[e.NewValue.Name].Add(sender);
    }

    private void Entity_TextStyleChanged(DxfObject sender, TableObjectChangedEventArgs<TextStyle> e)
    {
        if (e.OldValue != null)
        {
            TextStyles.References[e.OldValue.Name].Remove(sender);
        }

        if (e.NewValue == null)
        {
            return;
        }

        e.NewValue = TextStyles.Add(e.NewValue);
        TextStyles.References[e.NewValue.Name].Add(sender);
    }

    private void Entity_LinetypeChanged(DxfObject sender, TableObjectChangedEventArgs<Linetype> e)
    {
        if (e.OldValue != null)
        {
            Linetypes.References[e.OldValue.Name].Remove(sender);
        }

        if (e.NewValue == null)
        {
            return;
        }

        e.NewValue = Linetypes.Add(e.NewValue);
        Linetypes.References[e.NewValue.Name].Add(sender);
    }

    private void Entity_LayerChanged(DxfObject sender, TableObjectChangedEventArgs<Layer> e)
    {
        if (e.OldValue != null)
        {
            Layers.References[e.OldValue.Name].Remove(sender);
        }

        if (e.NewValue == null)
        {
            return;
        }

        e.NewValue = Layers.Add(e.NewValue);
        Layers.References[e.NewValue.Name].Add(sender);
    }

    private void Insert_AttributeAdded(Insert sender, AttributeChangeEventArgs e)
    {
        NumHandles = e.Item.AssignHandle(NumHandles);

        e.Item.Layer = Layers.Add(e.Item.Layer);
        Layers.References[e.Item.Layer.Name].Add(e.Item);
        e.Item.LayerChanged += Entity_LayerChanged;

        e.Item.Linetype = Linetypes.Add(e.Item.Linetype);
        Linetypes.References[e.Item.Linetype.Name].Add(e.Item);
        e.Item.LinetypeChanged += Entity_LinetypeChanged;

        e.Item.Style = TextStyles.Add(e.Item.Style);
        TextStyles.References[e.Item.Style.Name].Add(e.Item);
        e.Item.TextStyleChanged += Entity_TextStyleChanged;
    }

    private void Insert_AttributeRemoved(Insert sender, AttributeChangeEventArgs e)
    {
        Layers.References[e.Item.Layer.Name].Remove(e.Item);
        e.Item.LayerChanged -= Entity_LayerChanged;

        Linetypes.References[e.Item.Linetype.Name].Remove(e.Item);
        e.Item.LinetypeChanged -= Entity_LinetypeChanged;

        TextStyles.References[e.Item.Style.Name].Remove(e.Item);
        e.Item.TextStyleChanged -= Entity_TextStyleChanged;
    }

    //private void Insert_BlockChanged(Insert sender, TableObjectChangedEventArgs<Block> e)
    //{
    //    this.blocks.References[e.OldValue.Name].Remove(sender);

    //    e.NewValue = this.blocks.Add(e.NewValue);
    //    this.blocks.References[e.NewValue.Name].Add(sender);
    //}

    private void Hatch_BoundaryPathAdded(Hatch sender, ObservableCollectionEventArgs<HatchBoundaryPath> e)
    {
        Layout layout = sender.Owner.Record.Layout;
        foreach (EntityObject entity in e.Item.Entities)
        {
            // the hatch belongs to a layout
            if (entity.Owner != null)
            {
                // the hatch and its entities must belong to the same document or block
                if (!ReferenceEquals(entity.Owner.Record.Layout, layout))
                {
                    throw new ArgumentException(
                        "The HatchBoundaryPath entity and the Hatch entity must belong to the same layout and document. Clone it instead.");
                }
                // there is no need to do anything else we will not add the same entity twice
            }
            else
            {
                // we will add the new entity to the same document and layout of the hatch
                Blocks[layout.AssociatedBlock.Name].Entities.Add(entity);
            }
        }
    }

    private void Hatch_BoundaryPathRemoved(Hatch sender, ObservableCollectionEventArgs<HatchBoundaryPath> e)
    {
        foreach (EntityObject entity in e.Item.Entities)
        {
            Entities.Remove(entity);
        }
    }

    private void Viewport_ClippingBoundaryAdded(Viewport sender, EntityChangeEventArgs e)
    {
        Layout layout = sender.Owner.Record.Layout;
        // the viewport belongs to a layout
        if (e.Item.Owner != null)
        {
            // the viewport clipping boundary and its entities must belong to the same document or block
            if (!ReferenceEquals(e.Item.Owner.Record.Layout, layout))
            {
                throw new ArgumentException(
                    "The viewport clipping boundary entity and the Viewport entity must belong to the same layout and document. Clone it instead.");
            }
            // there is no need to do anything else we will not add the same entity twice
        }
        else
        {
            // we will add the new entity to the same document and layout of the hatch
            Blocks[layout.AssociatedBlock.Name].Entities.Add(e.Item);
        }
    }

    private void Viewport_ClippingBoundaryRemoved(Viewport sender, EntityChangeEventArgs e)
    {
        Entities.Remove(e.Item);
    }

    private void Image_ImageDefinitionChanged(Image sender, TableObjectChangedEventArgs<ImageDefinition> e)
    {
        ImageDefinitions.References[e.OldValue.Name].Remove(sender);

        e.NewValue = ImageDefinitions.Add(e.NewValue);
        ImageDefinitions.References[e.OldValue.Name].Add(sender);
    }

    private void Underlay_UnderlayDefinitionChanged(Underlay sender, TableObjectChangedEventArgs<UnderlayDefinition> e)
    {
        switch (e.OldValue.Type)
        {
            case UnderlayType.DGN:
                UnderlayDgnDefinitions.References[e.OldValue.Name].Remove(sender);
                break;
            case UnderlayType.DWF:
                UnderlayDwfDefinitions.References[e.OldValue.Name].Remove(sender);
                break;
            case UnderlayType.PDF:
                UnderlayPdfDefinitions.References[e.OldValue.Name].Remove(sender);
                break;
        }

        switch (e.NewValue.Type)
        {
            case UnderlayType.DGN:
                e.NewValue = UnderlayDgnDefinitions.Add((UnderlayDgnDefinition)e.NewValue);
                UnderlayDgnDefinitions.References[e.NewValue.Name].Add(sender);
                break;
            case UnderlayType.DWF:
                e.NewValue = UnderlayDwfDefinitions.Add((UnderlayDwfDefinition)e.NewValue);
                UnderlayDwfDefinitions.References[e.NewValue.Name].Add(sender);
                break;
            case UnderlayType.PDF:
                e.NewValue = UnderlayPdfDefinitions.Add((UnderlayPdfDefinition)e.NewValue);
                UnderlayPdfDefinitions.References[e.NewValue.Name].Add(sender);
                break;
        }
    }

    private void Shape_StyleChanged(Shape sender, TableObjectChangedEventArgs<ShapeStyle> e)
    {
        ShapeStyles.References[e.OldValue.Name].Remove(sender);

        e.NewValue = ShapeStyles.Add(e.NewValue);
        ShapeStyles.References[e.NewValue.Name].Add(sender);
    }

    private void AddedObjects_BeforeAddItem(ObservableDictionary<string, DxfObject> sender,
        ObservableDictionaryEventArgs<string, DxfObject> e)
    {
    }

    private void AddedObjects_AddItem(ObservableDictionary<string, DxfObject> sender,
        ObservableDictionaryEventArgs<string, DxfObject> e)
    {
        DxfObject o = e.Item.Value;
        if (o != null)
        {
            foreach (string appReg in o.XData.AppIds)
            {
                o.XData[appReg].ApplicationRegistry = ApplicationRegistries.Add(o.XData[appReg].ApplicationRegistry);
                ApplicationRegistries.References[appReg].Add(e.Item.Value);
            }

            o.XDataAddAppReg += DxfObject_XDataAddAppReg;
            o.XDataRemoveAppReg += DxfObject_XDataRemoveAppReg;
        }
    }

    private void AddedObjects_BeforeRemoveItem(ObservableDictionary<string, DxfObject> sender,
        ObservableDictionaryEventArgs<string, DxfObject> e)
    {
    }

    private void AddedObjects_RemoveItem(ObservableDictionary<string, DxfObject> sender,
        ObservableDictionaryEventArgs<string, DxfObject> e)
    {
        DxfObject o = e.Item.Value;
        if (o != null)
        {
            foreach (string appReg in o.XData.AppIds)
            {
                ApplicationRegistries.References[appReg].Remove(e.Item.Value);
            }

            o.XDataAddAppReg -= DxfObject_XDataAddAppReg;
            o.XDataRemoveAppReg -= DxfObject_XDataRemoveAppReg;
        }
    }

    private void DxfObject_XDataAddAppReg(DxfObject sender, ObservableCollectionEventArgs<ApplicationRegistry> e)
    {
        sender.XData[e.Item.Name].ApplicationRegistry =
            ApplicationRegistries.Add(sender.XData[e.Item.Name].ApplicationRegistry);
        ApplicationRegistries.References[e.Item.Name].Add(sender);
    }

    private void DxfObject_XDataRemoveAppReg(DxfObject sender, ObservableCollectionEventArgs<ApplicationRegistry> e)
    {
        ApplicationRegistries.References[e.Item.Name].Remove(sender);
    }
}
