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

namespace netDxf.Tables;

/// <summary>
/// Represents a shape linetype segment.
/// </summary>
public class LinetypeShapeSegment :
    LinetypeSegment
{
    /// <summary>
    /// Represents the method that will handle shape style change notifications for a <see cref="LinetypeShapeSegment"/>.
    /// </summary>
    /// <param name="sender">The linetype shape segment whose style changed.</param>
    /// <param name="e">The event data containing the old and new shape styles.</param>
    public delegate void ShapeStyleChangedEventHandler(LinetypeShapeSegment sender,
        TableObjectChangedEventArgs<ShapeStyle> e);

    /// <summary>
    /// Occurs when the shape style of the linetype segment changes.
    /// </summary>
    public event ShapeStyleChangedEventHandler ShapeStyleChanged;

    /// <summary>
    /// Raises the <see cref="ShapeStyleChanged"/> event.
    /// </summary>
    /// <param name="oldShapeStyle">The previous shape style.</param>
    /// <param name="newShapeStyle">The new shape style.</param>
    /// <returns>The shape style to assign after the event has been handled.</returns>
    protected virtual ShapeStyle OnShapeStyleChangedEvent(ShapeStyle oldShapeStyle, ShapeStyle newShapeStyle)
    {
        ShapeStyleChangedEventHandler ae = ShapeStyleChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<ShapeStyle> eventArgs = new(oldShapeStyle, newShapeStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newShapeStyle;
    }

    private string name;
    private ShapeStyle style;
    private double rotation;

    /// <summary>
    /// Initializes a new instance of the <see cref="LinetypeShapeSegment"/> class.
    /// </summary>
    /// <param name="name">Shape name of the linetype segment.</param>
    /// <param name="style">File where the shape of the linetype segment is defined.</param>
    /// <remarks>
    /// The shape must be defined in the .shx shape definitions file.<br />
    /// The DXF instead of saving the shape name, as the Shape entity or the shape linetype segments definition in a .lin file,
    /// it stores the shape number. Therefore when saving a DXF file the shape number will be obtained reading the .shp file.<br />
    /// It is required that the equivalent .shp file to be also present in the same folder or one of the support folders defined in the <see cref="DxfDocument"/>.<br />
    /// </remarks>
    public LinetypeShapeSegment(string name, ShapeStyle style) : this(name, style, 1.0, Vector2.Zero,
        LinetypeSegmentRotationType.Relative, 0.0, 1.0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LinetypeShapeSegment"/> class.
    /// </summary>
    /// <param name="name">Shape name of the linetype segment.</param>
    /// <param name="style">File where the shape of the linetype segment is defined.</param>
    /// <param name="length">Dash, dot, or space length of the linetype segment.</param>
    /// <remarks>
    /// The shape must be defined in the .shx shape definitions file.<br />
    /// The DXF instead of saving the shape name, as the Shape entity or the shape linetype segments definition in a .lin file,
    /// it stores the shape number. Therefore when saving a DXF file the shape number will be obtained reading the .shp file.<br />
    /// It is required that the equivalent .shp file to be also present in the same folder or one of the support folders defined in the <see cref="DxfDocument"/>.<br />
    /// </remarks>
    public LinetypeShapeSegment(string name, ShapeStyle style, double length) : this(name, style, length, Vector2.Zero,
        LinetypeSegmentRotationType.Relative, 0.0, 1.0)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LinetypeShapeSegment"/> class.
    /// </summary>
    /// <param name="name">Shape name of the linetype segment.</param>
    /// <param name="style">File where the shape of the linetype segment is defined.</param>
    /// <param name="length">Dash, dot, or space length of the linetype segment.</param>
    /// <param name="offset">Shift of the shape along the line.</param>
    /// <param name="rotationType">Type of rotation defined by the rotation value.</param>
    /// <param name="rotation">Rotation of the shape.</param>
    /// <param name="scale">Scale of the shape.</param>
    /// <remarks>
    /// The shape must be defined in the .shx shape definitions file.<br />
    /// The DXF instead of saving the shape name, as the Shape entity or the shape linetype segments definition in a .lin file,
    /// it stores the shape number. Therefore when saving a DXF file the shape number will be obtained reading the .shp file.<br />
    /// It is required that the equivalent .shp file to be also present in the same folder or one of the support folders defined in the <see cref="DxfDocument"/>.<br />
    /// </remarks>
    public LinetypeShapeSegment(string name, ShapeStyle style, double length, Vector2 offset,
        LinetypeSegmentRotationType rotationType, double rotation, double scale)
        : base(LinetypeSegmentType.Shape, length)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentNullException(nameof(name),
                "The linetype shape name should be at least one character long.");
        }

        this.name = name;
        this.style = style ?? throw new ArgumentNullException(nameof(style));
        Offset = offset;
        RotationType = rotationType;
        this.rotation = MathHelper.NormalizeAngle(rotation);
        Scale = scale;
    }

    /// <summary>
    /// Gets or sets the name of the shape.
    /// </summary>
    /// <remarks>
    /// The shape must be defined in the .shx shape definitions file.<br />
    /// The DXF instead of saving the shape name, as the Shape entity or the shape linetype segments definition in a .lin file,
    /// it stores the shape number. Therefore when saving a DXF file the shape number will be obtained reading the .shx file.
    /// </remarks>
    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new ArgumentNullException(nameof(value),
                    "The linetype shape name should be at least one character long.");
            }

            name = value;
        }
    }

    /// <summary>
    /// Gets the shape style.
    /// </summary>
    /// <remarks>
    /// It is required that the equivalent .shp file to be also present in the same folder or one of the support folders defined in the <see cref="DxfDocument"/>.<br />
    /// </remarks>
    public ShapeStyle Style
    {
        get => style;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            style = OnShapeStyleChangedEvent(style, value);
        }
    }

    /// <summary>
    /// Gets or sets the shift of the shape along the line.
    /// </summary>
    public Vector2 Offset { get; set; }

    /// <summary>
    /// Gets or sets the type of rotation defined by the rotation value upright, relative, or absolute.
    /// </summary>
    public LinetypeSegmentRotationType RotationType { get; set; }

    /// <summary>
    /// Gets or sets the angle in degrees of the shape.
    /// </summary>
    public double Rotation
    {
        get => rotation;
        set => rotation = MathHelper.NormalizeAngle(value);
    }

    /// <summary>
    /// Gets or sets the scale of the shape relative to the scale of the line type.
    /// </summary>
    public double Scale { get; set; }

    /// <summary>
    /// Creates a new <see cref="LinetypeShapeSegment"/> that is a copy of the current instance.
    /// </summary>
    /// <returns>A new <see cref="LinetypeShapeSegment"/> that is a copy of this instance.</returns>
    public override object Clone()
    {
        return new LinetypeShapeSegment(name, (ShapeStyle)style.Clone(), Length)
        {
            Offset = Offset,
            RotationType = RotationType,
            Rotation = rotation,
            Scale = Scale
        };
    }
}
