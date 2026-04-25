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
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using netDxf.Collections;

namespace netDxf.Tables;

/// <summary>
/// Represents a line type. Simple and complex line types are supported.
/// </summary>
public class Linetype :
    TableObject
{
    /// <summary>
    /// Represents the method that will handle notifications when a segment is added to a <see cref="Linetype"/>.
    /// </summary>
    /// <param name="sender">The linetype whose segment collection changed.</param>
    /// <param name="e">The event data containing the added segment.</param>
    public delegate void LinetypeSegmentAddedEventHandler(Linetype sender, LinetypeSegmentChangeEventArgs e);

    /// <summary>
    /// Occurs when a linetype segment is added.
    /// </summary>
    public event LinetypeSegmentAddedEventHandler LinetypeSegmentAdded;

    /// <summary>
    /// Raises the <see cref="LinetypeSegmentAdded"/> event.
    /// </summary>
    /// <param name="item">The segment that was added.</param>
    protected virtual void OnLinetypeSegmentAddedEvent(LinetypeSegment item)
    {
        LinetypeSegmentAddedEventHandler ae = LinetypeSegmentAdded;
        ae?.Invoke(this, new LinetypeSegmentChangeEventArgs(item));
    }

    /// <summary>
    /// Represents the method that will handle notifications when a segment is removed from a <see cref="Linetype"/>.
    /// </summary>
    /// <param name="sender">The linetype whose segment collection changed.</param>
    /// <param name="e">The event data containing the removed segment.</param>
    public delegate void LinetypeSegmentRemovedEventHandler(Linetype sender, LinetypeSegmentChangeEventArgs e);

    /// <summary>
    /// Occurs when a linetype segment is removed.
    /// </summary>
    public event LinetypeSegmentRemovedEventHandler LinetypeSegmentRemoved;

    /// <summary>
    /// Raises the <see cref="LinetypeSegmentRemoved"/> event.
    /// </summary>
    /// <param name="item">The segment that was removed.</param>
    protected virtual void OnLinetypeSegmentRemovedEvent(LinetypeSegment item)
    {
        LinetypeSegmentRemovedEventHandler ae = LinetypeSegmentRemoved;
        ae?.Invoke(this, new LinetypeSegmentChangeEventArgs(item));
    }

    /// <summary>
    /// Represents the method that will handle text segment style change notifications for a <see cref="Linetype"/>.
    /// </summary>
    /// <param name="sender">The linetype whose text segment style changed.</param>
    /// <param name="e">The event data containing the old and new text styles.</param>
    public delegate void LinetypeTextSegmentStyleChangedEventHandler(Linetype sender,
        TableObjectChangedEventArgs<TextStyle> e);

    /// <summary>
    /// Occurs when the style of a text segment changes.
    /// </summary>
    public event LinetypeTextSegmentStyleChangedEventHandler LinetypeTextSegmentStyleChanged;

    /// <summary>
    /// Raises the <see cref="LinetypeTextSegmentStyleChanged"/> event.
    /// </summary>
    /// <param name="oldTextStyle">The previous text style.</param>
    /// <param name="newTextStyle">The new text style.</param>
    /// <returns>The text style to assign after the event has been handled.</returns>
    protected virtual TextStyle OnLinetypeTextSegmentStyleChangedEvent(TextStyle oldTextStyle, TextStyle newTextStyle)
    {
        LinetypeTextSegmentStyleChangedEventHandler ae = LinetypeTextSegmentStyleChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<TextStyle> eventArgs = new(oldTextStyle, newTextStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newTextStyle;
    }

    /// <summary>
    /// Represents the method that will handle shape segment style change notifications for a <see cref="Linetype"/>.
    /// </summary>
    /// <param name="sender">The linetype whose shape segment style changed.</param>
    /// <param name="e">The event data containing the old and new shape styles.</param>
    public delegate void LinetypeShapeSegmentStyleChangedEventHandler(Linetype sender,
        TableObjectChangedEventArgs<ShapeStyle> e);

    /// <summary>
    /// Occurs when the style of a shape segment changes.
    /// </summary>
    public event LinetypeShapeSegmentStyleChangedEventHandler LinetypeShapeSegmentStyleChanged;

    /// <summary>
    /// Raises the <see cref="LinetypeShapeSegmentStyleChanged"/> event.
    /// </summary>
    /// <param name="oldShapeStyle">The previous shape style.</param>
    /// <param name="newShapeStyle">The new shape style.</param>
    /// <returns>The shape style to assign after the event has been handled.</returns>
    protected virtual ShapeStyle OnLinetypeShapeSegmentStyleChangedEvent(ShapeStyle oldShapeStyle,
        ShapeStyle newShapeStyle)
    {
        LinetypeShapeSegmentStyleChangedEventHandler ae = LinetypeShapeSegmentStyleChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<ShapeStyle> eventArgs = new(oldShapeStyle, newShapeStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newShapeStyle;
    }

    private string description;

    /// <summary>
    /// ByLayer line type name.
    /// </summary>
    public const string ByLayerName = "ByLayer";

    /// <summary>
    /// ByBlock line type name.
    /// </summary>
    public const string ByBlockName = "ByBlock";

    /// <summary>
    /// Default line type name.
    /// </summary>
    public const string DefaultName = "Continuous";

    /// <summary>
    /// Gets the ByLayer line type.
    /// </summary>
    public static Linetype ByLayer => new(ByLayerName);

    /// <summary>
    /// Gets the ByBlock line type.
    /// </summary>
    public static Linetype ByBlock => new(ByBlockName);

    /// <summary>
    /// Gets the predefined continuous line.
    /// </summary>
    public static Linetype Continuous => new(DefaultName, "Solid line");

    /// <summary>
    /// Gets a predefined center line.
    /// </summary>
    public static Linetype Center
    {
        get
        {
            List<LinetypeSegment> segments =
            [
                new LinetypeSimpleSegment(1.25),
                new LinetypeSimpleSegment(-0.25),
                new LinetypeSimpleSegment(0.25),
                new LinetypeSimpleSegment(-0.25)
            ];

            return new Linetype("Center", segments, "Center, ____ _ ____ _ ____ _ ____ _ ____ _ ____");
        }
    }

    /// <summary>
    /// Gets a predefined dash dot line.
    /// </summary>
    public static Linetype DashDot
    {
        get
        {
            List<LinetypeSegment> segments =
            [
                new LinetypeSimpleSegment(0.5),
                new LinetypeSimpleSegment(-0.25),
                new LinetypeSimpleSegment(0.0),
                new LinetypeSimpleSegment(-0.25)
            ];

            return new Linetype("Dashdot", segments, "Dash dot, __ . __ . __ . __ . __ . __ . __ . __");
        }
    }

    /// <summary>
    /// Gets a predefined dashed line
    /// </summary>
    public static Linetype Dashed
    {
        get
        {
            List<LinetypeSegment> segments =
            [
                new LinetypeSimpleSegment(0.5),
                new LinetypeSimpleSegment(-0.25)
            ];

            return new Linetype("Dashed", segments, "Dashed, __ __ __ __ __ __ __ __ __ __ __ __ __ _");
        }
    }

    /// <summary>
    /// Gets a predefined dot line
    /// </summary>
    public static Linetype Dot
    {
        get
        {
            List<LinetypeSegment> segments =
            [
                new LinetypeSimpleSegment(0.0),
                new LinetypeSimpleSegment(-0.25)
            ];

            return new Linetype("Dot", segments, "Dot, . . . . . . . . . . . . . . . . . . . . . . . .");
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Linetype"/> class.
    /// </summary>
    /// <param name="name">Line type name.</param>
    public Linetype(string name)
        : this(name, null, string.Empty, true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Linetype"/> class.
    /// </summary>
    /// <param name="name">Line type name.</param>
    /// <param name="description">Line type description.</param>
    public Linetype(string name, string description)
        : this(name, null, description, true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Linetype"/> class.
    /// </summary>
    /// <param name="name">Line type name.</param>
    /// <param name="segments">List of linetype segments.</param>
    public Linetype(string name, IEnumerable<LinetypeSegment> segments)
        : this(name, segments, string.Empty, true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Linetype"/> class.
    /// </summary>
    /// <param name="name">Line type name.</param>
    /// <param name="segments">List of linetype segments.</param>
    /// <param name="description">Line type description.</param>
    public Linetype(string name, IEnumerable<LinetypeSegment> segments, string description)
        : this(name, segments, description, true)
    {
    }

    internal Linetype(string name, IEnumerable<LinetypeSegment> segments, string description, bool checkName)
        : base(name, DxfObjectCode.Linetype, checkName)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name), "The line type name should be at least one character long.");
        }

        IsReserved = name.Equals(ByLayerName, StringComparison.OrdinalIgnoreCase) ||
                     name.Equals(ByBlockName, StringComparison.OrdinalIgnoreCase) ||
                     name.Equals(DefaultName, StringComparison.OrdinalIgnoreCase);
        this.description = string.IsNullOrEmpty(description) ? string.Empty : description;

        Segments = [];
        Segments.BeforeAddItem += Segments_BeforeAddItem;
        Segments.AddItem += Segments_AddItem;
        Segments.BeforeRemoveItem += Segments_BeforeRemoveItem;
        Segments.RemoveItem += Segments_RemoveItem;
        if (segments != null)
        {
            Segments.AddRange(segments);
        }
    }

    /// <summary>
    /// Defines if the line type is defined by layer.
    /// </summary>
    public bool IsByLayer => Name.Equals(ByLayerName, StringComparison.InvariantCultureIgnoreCase);

    /// <summary>
    /// Defines if the line type is defined by block.
    /// </summary>
    public bool IsByBlock => Name.Equals(ByBlockName, StringComparison.InvariantCultureIgnoreCase);

    /// <summary>
    /// Gets or sets the line type description.
    /// </summary>
    /// <remarks>
    /// New line characters are not allowed.
    /// </remarks>
    public string Description
    {
        get => description;
        set => description = string.IsNullOrEmpty(value) ? string.Empty : value;
    }

    /// <summary>
    /// Gets the list of line type segments.
    /// </summary>
    public ObservableCollection<LinetypeSegment> Segments { get; }

    /// <summary>
    /// Gets the owner of the actual DXF object.
    /// </summary>
    public new Linetypes Owner
    {
        get => (Linetypes)base.Owner;
        internal set => base.Owner = value;
    }

    /// <summary>
    /// Gets the total length of the line type.
    /// </summary>
    public double Length()
    {
        double result = 0.0;
        foreach (LinetypeSegment s in Segments)
        {
            result += Math.Abs(s.Length);
        }

        return result;
    }

    /// <summary>
    /// Gets the list of linetype names defined in a LIN file.
    /// </summary>
    /// <param name="file">Linetype definitions file.</param>
    /// <returns>List of linetype names contained in the specified LIN file.</returns>
    public static List<string> NamesFromFile(string file)
    {
        if (string.IsNullOrEmpty(file))
        {
            throw new ArgumentNullException(nameof(file));
        }

        if (!string.Equals(Path.GetExtension(file), ".LIN", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("The linetype definitions file must have the extension LIN.", nameof(file));
        }

        List<string> names = [];
        using StreamReader reader = new(File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), true);
        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            if (line == null)
            {
                throw new FileLoadException("Unknown error reading LIN file.", file);
            }

            // every line type definition starts with '*'
            if (!line.StartsWith("*"))
            {
                continue;
            }

            // reading line type name and description
            int endName = line.IndexOf(',');
            // the first semicolon divides the name from the description that might contain more semicolons
            names.Add(line.Substring(1, endName - 1));
        }

        return names;
    }

    /// <summary>
    /// Creates a new line type from the definition in a LIN file.
    /// </summary>
    /// <param name="file">Lin file where the definition is located.</param>
    /// <param name="linetypeName">Name of the line type definition to read (ignore case).</param>
    /// <returns>The linetype defined in the LIN file with the specified name, null if the linetype has not been found in the linetype definitions file.</returns>
    public static Linetype Load(string file, string linetypeName)
    {
        if (string.IsNullOrEmpty(file))
        {
            throw new ArgumentNullException(nameof(file));
        }

        if (!string.Equals(Path.GetExtension(file), ".LIN", StringComparison.InvariantCultureIgnoreCase))
        {
            throw new ArgumentException("The linetype definitions file must have the extension LIN.", nameof(file));
        }

        if (string.IsNullOrEmpty(linetypeName))
        {
            return null;
        }

        Linetype linetype = null;
        List<LinetypeSegment> segments = [];
        using StreamReader reader = new(File.Open(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), true);
        while (!reader.EndOfStream)
        {
            string line = reader.ReadLine();
            if (line == null)
            {
                throw new FileLoadException("Unknown error reading LIN file.", file);
            }

            // every line type definition starts with '*'
            if (!line.StartsWith("*"))
            {
                continue;
            }

            // reading line type name and description
            int endName = line.IndexOf(','); // the first comma divides the name from the description that might contain more commas
            string name = line.Substring(1, endName - 1);
            string description = line.Substring(endName + 1, line.Length - endName - 1);

            // remove start and end spaces
            description = description.Trim();

            if (name.Equals(linetypeName, StringComparison.OrdinalIgnoreCase))
            {
                // we have found the line type name, the next line of the file contains the line type definition
                line = reader.ReadLine();
                if (line == null)
                {
                    throw new FileLoadException("Unknown error reading LIN file.", file);
                }

                string[] tokens = Regex.Split(line, ",(?=(?:[^\"]*\"[^\"]*\")*[^\"]*$)");

                // the index 0 is always A (alignment field)
                for (int i = 1; i < tokens.Length; i++)
                {
                    if (double.TryParse(tokens[i], NumberStyles.Float, CultureInfo.InvariantCulture, out double length))
                    {
                        // is the length followed by a shape or text segment
                        if (i + 1 < tokens.Length)
                        {
                            if (tokens[i + 1].StartsWith("["))
                            {
                                List<string> data = [];

                                // there are two kinds of complex linetype Text and Shape, the data is enclosed in brackets
                                for (++i; i < tokens.Length; i++)
                                {
                                    data.Add(tokens[i]);

                                    // text and shape data must be enclosed by brackets
                                    if (i >= tokens.Length)
                                    {
                                        throw new FormatException("The linetype definition is not well formatted.");
                                    }

                                    if (tokens[i].EndsWith("]"))
                                    {
                                        break;
                                    }
                                }

                                LinetypeSegment segment = ReadLineTypeComplexSegment(data.ToArray(), length);
                                if (segment != null)
                                {
                                    segments.Add(segment);
                                }
                            }
                            else
                            {
                                segments.Add(new LinetypeSimpleSegment(length));
                            }
                        }
                        else
                        {
                            segments.Add(new LinetypeSimpleSegment(length));
                        }
                    }
                    else
                    {
                        throw new FormatException("The linetype definition is not well formatted.");
                    }
                }

                linetype = new Linetype(name, segments, description);
                break;
            }
        }

        return linetype;
    }

    /// <summary>
    /// Saves the current linetype to the specified file, if the file does not exist it creates a new one.
    /// </summary>
    /// <param name="file">File where the current linetype will be saved.</param>
    public void Save(string file)
    {
        StringBuilder sb = new();

        sb.AppendLine($"*{Name},{description}");
        sb.Append("A"); // A (alignment field)
        foreach (LinetypeSegment s in Segments)
        {
            switch (s.Type)
            {
                case LinetypeSegmentType.Simple:
                    sb.Append(FormattableString.Invariant($",{s.Length}"));
                    break;
                case LinetypeSegmentType.Text:
                    LinetypeTextSegment ts = (LinetypeTextSegment)s;
                    string trt = ts.RotationType switch
                    {
                        LinetypeSegmentRotationType.Absolute => "A=",
                        LinetypeSegmentRotationType.Relative => "R=",
                        LinetypeSegmentRotationType.Upright => "U=",
                        _ => "R="
                    };

                    sb.Append(string.Format(",{0},[\"{1}\",{2},S={3},{4}{5},X={6},Y={7}]",
                        ts.Length.ToString(CultureInfo.InvariantCulture),
                        ts.Text,
                        ts.Style.Name,
                        ts.Scale.ToString(CultureInfo.InvariantCulture),
                        trt,
                        ts.Rotation.ToString(CultureInfo.InvariantCulture),
                        ts.Offset.X.ToString(CultureInfo.InvariantCulture),
                        ts.Offset.Y.ToString(CultureInfo.InvariantCulture)));
                    break;
                case LinetypeSegmentType.Shape:
                    LinetypeShapeSegment ss = (LinetypeShapeSegment)s;
                    string srt = ss.RotationType switch
                    {
                        LinetypeSegmentRotationType.Absolute => "A=",
                        LinetypeSegmentRotationType.Relative => "R=",
                        LinetypeSegmentRotationType.Upright => "U=",
                        _ => "R="
                    };

                    sb.Append(string.Format(",{0},[{1},{2},S={3},{4}{5},X={6},Y={7}]",
                        ss.Length.ToString(CultureInfo.InvariantCulture),
                        ss.Name,
                        ss.Style.File,
                        ss.Scale.ToString(CultureInfo.InvariantCulture),
                        srt,
                        ss.Rotation.ToString(CultureInfo.InvariantCulture),
                        ss.Offset.X.ToString(CultureInfo.InvariantCulture),
                        ss.Offset.Y.ToString(CultureInfo.InvariantCulture)));
                    break;
            }
        }

        sb.Append(Environment.NewLine);

        File.AppendAllText(file, sb.ToString());
    }

    private static LinetypeSegment ReadLineTypeComplexSegment(string[] data, double length)
    {
        // the data is enclosed in brackets
        Debug.Assert(data[0][0] == '[' || data[data.Length - 1][data[data.Length - 1].Length - 1] == ']',
            "The data is enclosed in brackets.");

        // the first data item in a complex linetype definition segment
        // can be a shape name or a text string, the last always is enclosed in ""
        LinetypeSegmentType type = data[0][1] == '"' ? LinetypeSegmentType.Text : LinetypeSegmentType.Shape;

        // remove the start and end brackets
        data[0] = data[0].Remove(0, 1);
        data[data.Length - 1] = data[data.Length - 1].Remove(data[data.Length - 1].Length - 1, 1);

        Vector2 position = Vector2.Zero;
        LinetypeSegmentRotationType rotationType = LinetypeSegmentRotationType.Relative;
        double rotation = 0.0;
        double scale = 0.1;

        // at least two items must be present the shape name and file
        if (data.Length < 2)
        {
            return null;
        }

        string name = data[0].Trim('"');
        string style = data[1];
        for (int i = 2; i < data.Length; i++)
        {
            string value = data[i].Remove(0, 2);
            if (data[i].StartsWith("X=", StringComparison.InvariantCultureIgnoreCase))
            {
                position.X = double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
            }
            else if (data[i].StartsWith("Y=", StringComparison.InvariantCultureIgnoreCase))
            {
                position.Y = double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
            }
            else if (data[i].StartsWith("S=", StringComparison.InvariantCultureIgnoreCase))
            {
                scale = double.Parse(value, NumberStyles.Float, CultureInfo.InvariantCulture);
                if (scale <= 0.0)
                {
                    scale = 0.1;
                }
            }
            else if (data[i].StartsWith("A=", StringComparison.InvariantCultureIgnoreCase))
            {
                rotationType = LinetypeSegmentRotationType.Absolute;
                rotation = ReadRotation(value);
            }
            else if (data[i].StartsWith("R=", StringComparison.InvariantCultureIgnoreCase))
            {
                rotationType = LinetypeSegmentRotationType.Relative;
                rotation = ReadRotation(value);
            }
            else if (data[i].StartsWith("U=", StringComparison.InvariantCultureIgnoreCase))
            {
                rotationType = LinetypeSegmentRotationType.Upright;
                rotation = ReadRotation(value);
            }
        }

        LinetypeSegment segment = null;
        switch (type)
        {
            case LinetypeSegmentType.Text:
            {
                // complex text linetype segments only holds the name of the style
                TextStyle textStyle = new(style, TextStyle.DefaultFont);
                segment = new LinetypeTextSegment(name, textStyle, length, position, rotationType, rotation, scale);
                break;
            }
            case LinetypeSegmentType.Shape:
            {
                ShapeStyle shapeStyle = new(Path.GetFileNameWithoutExtension(style), style);
                segment = new LinetypeShapeSegment(name, shapeStyle, length, position, rotationType, rotation, scale);
                break;
            }
        }

        return segment;
    }

    private static double ReadRotation(string data)
    {
        if (data.EndsWith("D", StringComparison.InvariantCultureIgnoreCase))
        {
            // the angle is in degrees
            return double.Parse(data.Remove(data.Length - 1, 1), NumberStyles.Float, CultureInfo.InvariantCulture);
        }

        if (data.EndsWith("F", StringComparison.InvariantCultureIgnoreCase))
        {
            // the angle is in radians
            return double.Parse(data.Remove(data.Length - 1, 1), NumberStyles.Float, CultureInfo.InvariantCulture) *
                   MathHelper.RadToDeg;
        }

        if (data.EndsWith("G", StringComparison.InvariantCultureIgnoreCase))
        {
            // the angle is in gradians
            return double.Parse(data.Remove(data.Length - 1, 1), NumberStyles.Float, CultureInfo.InvariantCulture) *
                   MathHelper.GradToDeg;
        }

        return double.Parse(data, NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Checks if this instance has been referenced by other DxfObjects.
    /// </summary>
    /// <returns>
    /// Returns true if this instance has been referenced by other DxfObjects, false otherwise.
    /// It will always return false if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same value as the HasReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override bool HasReferences()
    {
        return Owner != null && Owner.HasReferences(Name);
    }

    /// <summary>
    /// Gets the list of DxfObjects referenced by this instance.
    /// </summary>
    /// <returns>
    /// A list of DxfObjectReference that contains the DxfObject referenced by this instance and the number of times it does.
    /// It will return null if this instance does not belong to a document.
    /// </returns>
    /// <remarks>
    /// This method returns the same list as the GetReferences method that can be found in the <see cref="TableObjects{T}"/> class.
    /// </remarks>
    public override List<DxfObjectReference> GetReferences()
    {
        return Owner?.GetReferences(Name);
    }

    /// <summary>
    /// Creates a new <see cref="Linetype"/> that is a copy of the current instance.
    /// </summary>
    /// <param name="newName">Linetype name of the copy.</param>
    /// <returns>A new <see cref="Linetype"/> that is a copy of this instance.</returns>
    public override TableObject Clone(string newName)
    {
        List<LinetypeSegment> items = new(Segments.Count);
        foreach (LinetypeSegment segment in Segments)
        {
            items.Add((LinetypeSegment)segment.Clone());
        }

        Linetype copy = new(newName, items, description);

        foreach (XData data in XData.Values)
        {
            copy.XData.Add((XData)data.Clone());
        }

        return copy;
    }

    /// <summary>
    /// Creates a new Linetype that is a copy of the current instance.
    /// </summary>
    /// <returns>A new Linetype that is a copy of this instance.</returns>
    public override object Clone()
    {
        return Clone(Name);
    }

    private void Segments_BeforeAddItem(ObservableCollection<LinetypeSegment> sender,
        ObservableCollectionEventArgs<LinetypeSegment> e)
    {
        // null items are not allowed
        e.Cancel = e.Item == null;
    }

    private void Segments_AddItem(ObservableCollection<LinetypeSegment> sender,
        ObservableCollectionEventArgs<LinetypeSegment> e)
    {
        OnLinetypeSegmentAddedEvent(e.Item);

        if (e.Item.Type == LinetypeSegmentType.Text)
        {
            ((LinetypeTextSegment)e.Item).TextStyleChanged += LinetypeTextSegment_StyleChanged;
        }

        if (e.Item.Type == LinetypeSegmentType.Shape)
        {
            ((LinetypeShapeSegment)e.Item).ShapeStyleChanged += LinetypeShapeSegment_StyleChanged;
        }
    }

    private void Segments_BeforeRemoveItem(ObservableCollection<LinetypeSegment> sender,
        ObservableCollectionEventArgs<LinetypeSegment> e)
    {
    }

    private void Segments_RemoveItem(ObservableCollection<LinetypeSegment> sender,
        ObservableCollectionEventArgs<LinetypeSegment> e)
    {
        OnLinetypeSegmentRemovedEvent(e.Item);

        if (e.Item.Type == LinetypeSegmentType.Text)
        {
            ((LinetypeTextSegment)e.Item).TextStyleChanged -= LinetypeTextSegment_StyleChanged;
        }

        if (e.Item.Type == LinetypeSegmentType.Shape)
        {
            ((LinetypeShapeSegment)e.Item).ShapeStyleChanged -= LinetypeShapeSegment_StyleChanged;
        }
    }

    private void LinetypeTextSegment_StyleChanged(LinetypeTextSegment sender, TableObjectChangedEventArgs<TextStyle> e)
    {
        e.NewValue = OnLinetypeTextSegmentStyleChangedEvent(e.OldValue, e.NewValue);
    }

    private void LinetypeShapeSegment_StyleChanged(LinetypeShapeSegment sender,
        TableObjectChangedEventArgs<ShapeStyle> e)
    {
        e.NewValue = OnLinetypeShapeSegmentStyleChangedEvent(e.OldValue, e.NewValue);
    }
}
