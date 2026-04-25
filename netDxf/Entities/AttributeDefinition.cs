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
using netDxf.Blocks;
using netDxf.Tables;

namespace netDxf.Entities;

/// <summary>
/// Represents an attribute definition.
/// </summary>
/// <remarks>
/// AutoCad allows to have duplicate tags in the attribute definitions list, but this library does not.
/// To have duplicate tags is not recommended in any way, since there will be now way to know which is the definition associated to the insert attribute.
/// </remarks>
public class AttributeDefinition :
    DxfObject,
    ICloneable
{
    /// <summary>
    /// Represents the method that will handle layer change notifications for an <see cref="AttributeDefinition"/>.
    /// </summary>
    /// <param name="sender">The attribute definition whose layer changed.</param>
    /// <param name="e">The event data containing the old and new layers.</param>
    public delegate void LayerChangedEventHandler(AttributeDefinition sender, TableObjectChangedEventArgs<Layer> e);

    /// <summary>
    /// Occurs when the attribute definition layer changes.
    /// </summary>
    public event LayerChangedEventHandler LayerChanged;

    /// <summary>
    /// Raises the <see cref="LayerChanged"/> event.
    /// </summary>
    /// <param name="oldLayer">The previous layer assigned to the attribute definition.</param>
    /// <param name="newLayer">The new layer assigned to the attribute definition.</param>
    /// <returns>The layer to assign after the event has been handled.</returns>
    protected virtual Layer OnLayerChangedEvent(Layer oldLayer, Layer newLayer)
    {
        LayerChangedEventHandler ae = LayerChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Layer> eventArgs = new(oldLayer, newLayer);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newLayer;
    }

    /// <summary>
    /// Represents the method that will handle linetype change notifications for an <see cref="AttributeDefinition"/>.
    /// </summary>
    /// <param name="sender">The attribute definition whose linetype changed.</param>
    /// <param name="e">The event data containing the old and new linetypes.</param>
    public delegate void LinetypeChangedEventHandler(AttributeDefinition sender,
        TableObjectChangedEventArgs<Linetype> e);

    /// <summary>
    /// Occurs when the attribute definition linetype changes.
    /// </summary>
    public event LinetypeChangedEventHandler LinetypeChanged;

    /// <summary>
    /// Raises the <see cref="LinetypeChanged"/> event.
    /// </summary>
    /// <param name="oldLinetype">The previous linetype assigned to the attribute definition.</param>
    /// <param name="newLinetype">The new linetype assigned to the attribute definition.</param>
    /// <returns>The linetype to assign after the event has been handled.</returns>
    protected virtual Linetype OnLinetypeChangedEvent(Linetype oldLinetype, Linetype newLinetype)
    {
        LinetypeChangedEventHandler ae = LinetypeChanged;
        if (ae != null)
        {
            TableObjectChangedEventArgs<Linetype> eventArgs = new(oldLinetype, newLinetype);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newLinetype;
    }

    /// <summary>
    /// Represents the method that will handle text style change notifications for an <see cref="AttributeDefinition"/>.
    /// </summary>
    /// <param name="sender">The attribute definition whose text style changed.</param>
    /// <param name="e">The event data containing the old and new text styles.</param>
    public delegate void TextStyleChangedEventHandler(AttributeDefinition sender,
        TableObjectChangedEventArgs<TextStyle> e);

    /// <summary>
    /// Occurs when the attribute definition text style changes.
    /// </summary>
    public event TextStyleChangedEventHandler TextStyleChange;

    /// <summary>
    /// Raises the <see cref="TextStyleChange"/> event.
    /// </summary>
    /// <param name="oldTextStyle">The previous text style assigned to the attribute definition.</param>
    /// <param name="newTextStyle">The new text style assigned to the attribute definition.</param>
    /// <returns>The text style to assign after the event has been handled.</returns>
    protected virtual TextStyle OnTextStyleChangedEvent(TextStyle oldTextStyle, TextStyle newTextStyle)
    {
        TextStyleChangedEventHandler ae = TextStyleChange;
        if (ae != null)
        {
            TableObjectChangedEventArgs<TextStyle> eventArgs = new(oldTextStyle, newTextStyle);
            ae(this, eventArgs);
            return eventArgs.NewValue;
        }

        return newTextStyle;
    }

    private AciColor color;
    private Layer layer;
    private Linetype linetype;
    private Transparency transparency;
    private double linetypeScale;
    private Vector3 normal;

    private string attValue;
    private TextStyle style;
    private double height;
    private double width;
    private double widthFactor;
    private double obliqueAngle;
    private double rotation;

    /// <summary>
    /// Initializes a new instance of the <see cref="AttributeDefinition"/> class.
    /// </summary>
    /// <param name="tag">Attribute identifier.</param>
    public AttributeDefinition(string tag)
        : this(tag, TextStyle.Default)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AttributeDefinition"/> class.
    /// </summary>
    /// <param name="tag">Attribute identifier.</param>
    /// <param name="style">Attribute <see cref="TextStyle">text style</see>.</param>
    public AttributeDefinition(string tag, TextStyle style)
        : this(tag, MathHelper.IsZero(style.Height) ? 1.0 : style.Height, style)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AttributeDefinition"/> class.
    /// </summary>
    /// <param name="tag">Attribute identifier.</param>
    /// <param name="textHeight">Height of the attribute definition text.</param>
    /// <param name="style">Attribute <see cref="TextStyle">text style</see>.</param>
    public AttributeDefinition(string tag, double textHeight, TextStyle style)
        : base(DxfObjectCode.AttributeDefinition)
    {
        if (string.IsNullOrEmpty(tag))
        {
            throw new ArgumentNullException(nameof(tag));
        }

        Tag = tag;
        Flags = AttributeFlags.None;
        Prompt = string.Empty;
        attValue = null;
        Position = Vector3.Zero;
        this.style = style ?? throw new ArgumentNullException(nameof(style));
        if (textHeight <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(textHeight), attValue,
                "The attribute definition text height must be greater than zero.");
        }

        height = textHeight;
        width = 1.0;
        widthFactor = style.WidthFactor;
        obliqueAngle = style.ObliqueAngle;
        rotation = 0.0;
        Alignment = TextAlignment.BaselineLeft;
        IsBackward = false;
        IsUpsideDown = false;
        color = AciColor.ByLayer;
        layer = Layer.Default;
        linetype = Linetype.ByLayer;
        Lineweight = Lineweight.ByLayer;
        transparency = Transparency.ByLayer;
        linetypeScale = 1.0;
        IsVisible = true;
        normal = Vector3.UnitZ;
    }

    /// <summary>
    /// Gets or sets the entity <see cref="AciColor">color</see>.
    /// </summary>
    public AciColor Color
    {
        get => color;
        set => color = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the entity <see cref="Layer">layer</see>.
    /// </summary>
    public Layer Layer
    {
        get => layer;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            layer = OnLayerChangedEvent(layer, value);
        }
    }

    /// <summary>
    /// Gets or sets the entity <see cref="Linetype">line type</see>.
    /// </summary>
    public Linetype Linetype
    {
        get => linetype;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            linetype = OnLinetypeChangedEvent(linetype, value);
        }
    }

    /// <summary>
    /// Gets or sets the entity line weight, one unit is always 1/100 mm (default = ByLayer).
    /// </summary>
    public Lineweight Lineweight { get; set; }

    /// <summary>
    /// Gets or sets layer transparency (default: ByLayer).
    /// </summary>
    public Transparency Transparency
    {
        get => transparency;
        set => transparency = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Gets or sets the entity line type scale.
    /// </summary>
    public double LinetypeScale
    {
        get => linetypeScale;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The line type scale must be greater than zero.");
            }

            linetypeScale = value;
        }
    }

    /// <summary>
    /// Gets or set the entity visibility.
    /// </summary>
    public bool IsVisible { get; set; }

    /// <summary>
    /// Gets or sets the entity <see cref="Vector3">normal</see>.
    /// </summary>
    public Vector3 Normal
    {
        get => normal;
        set
        {
            normal = Vector3.Normalize(value);
            if (Vector3.IsZero(normal))
            {
                throw new ArgumentException("The normal can not be the zero vector.", nameof(value));
            }
        }
    }

    /// <summary>
    /// Gets the attribute identifier.
    /// </summary>
    /// <remarks>
    /// Even thought the official DXF documentation clearly says that the attribute definition tag cannot contain spaces,
    /// most programs seems to allow them, but I cannot guarantee that all will behave this way.
    /// </remarks>
    public string Tag { get; }

    /// <summary>
    /// Gets or sets the attribute information text.
    /// </summary>
    /// <remarks>This is the text prompt shown to introduce the attribute value when new Insert entities are inserted into the drawing.</remarks>
    public string Prompt { get; set; }

    /// <summary>
    /// Gets or sets the text height.
    /// </summary>
    /// <remarks>
    /// Valid values must be greater than zero. Default: 1.0.<br />
    /// When Alignment.Aligned is used this value is not applicable, it will be automatically adjusted so the text will fit in the specified width.
    /// </remarks>
    public double Height
    {
        get => height;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "The height should be greater than zero.");
            }

            height = value;
        }
    }

    /// <summary>
    /// Gets or sets the text width, only applicable for text alignments <see cref="TextAlignment.Fit">fit</see> and <see cref="TextAlignment.Aligned">aligned</see>.
    /// </summary>
    /// <remarks>Valid values must be greater than zero. Default: 1.0.</remarks>
    public double Width
    {
        get => width;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The Text width must be greater than zero.");
            }

            width = value;
        }
    }

    /// <summary>
    /// Gets or sets the width factor.
    /// </summary>
    /// <remarks>
    /// Valid values range from 0.01 to 100. Default: 1.0.<br />
    /// When Alignment.Fit is used this value is not applicable, it will be automatically adjusted so the text will fit in the specified width.
    /// </remarks>
    public double WidthFactor
    {
        get => widthFactor;
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The width factor should be greater than zero.");
            }

            widthFactor = value;
        }
    }

    /// <summary>
    /// Gets or sets the font oblique angle.
    /// </summary>
    /// <remarks>Valid values range from -85 to 85. Default: 0.0.</remarks>
    public double ObliqueAngle
    {
        get => obliqueAngle;
        set
        {
            if (value is < -85.0 or > 85.0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), value,
                    "The oblique angle valid values range from -85 to 85.");
            }

            obliqueAngle = value;
        }
    }

    /// <summary>
    /// Gets or sets the attribute default value.
    /// </summary>
    public string Value
    {
        get => attValue;
        set => attValue = string.IsNullOrEmpty(value) ? string.Empty : value;
    }

    /// <summary>
    /// Gets or sets  the attribute text style.
    /// </summary>
    /// <remarks>
    /// The <see cref="TextStyle">text style</see> defines the basic properties of the information text.
    /// </remarks>
    public TextStyle Style
    {
        get => style;
        set
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            style = OnTextStyleChangedEvent(style, value);
        }
    }

    /// <summary>
    /// Gets or sets the attribute <see cref="Vector3">position</see> in object coordinates.
    /// </summary>
    public Vector3 Position { get; set; }

    /// <summary>
    /// Gets or sets the attribute flags.
    /// </summary>
    public AttributeFlags Flags { get; set; }

    /// <summary>
    /// Gets or sets the attribute text rotation in degrees.
    /// </summary>
    public double Rotation
    {
        get => rotation;
        set => rotation = MathHelper.NormalizeAngle(value);
    }

    /// <summary>
    /// Gets or sets the text alignment.
    /// </summary>
    public TextAlignment Alignment { get; set; }

    /// <summary>
    /// Gets or sets if the attribute definition text is backward (mirrored in X).
    /// </summary>
    public bool IsBackward { get; set; }

    /// <summary>
    /// Gets or sets if the attribute definition text is upside down (mirrored in Y).
    /// </summary>
    public bool IsUpsideDown { get; set; }

    /// <summary>
    /// Gets the owner of the actual DXF object.
    /// </summary>
    public new Block Owner
    {
        get => (Block)base.Owner;
        internal set => base.Owner = value;
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current attribute definition given a 3x3 transformation matrix and a translation vector.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <param name="translation">Translation vector.</param>
    /// <remarks>Matrix3 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public void TransformBy(Matrix3 transformation, Vector3 translation)
    {
        bool mirrText = Owner == null ? Text.DefaultMirrText : Owner.Record.Owner.Owner.DrawingVariables.MirrText;

        Vector3 newPosition = transformation * Position + translation;
        Vector3 newNormal = transformation * Normal;
        if (Vector3.Equals(Vector3.Zero, newNormal))
        {
            newNormal = Normal;
        }

        Matrix3 transOW = MathHelper.ArbitraryAxis(Normal);

        Matrix3 transWO = MathHelper.ArbitraryAxis(newNormal);
        transWO = transWO.Transpose();

        List<Vector2> uv = MathHelper.Transform(
            [
                WidthFactor * Height * Vector2.UnitX,
                new Vector2(Height * Math.Tan(ObliqueAngle * MathHelper.DegToRad), Height)
            ],
            Rotation * MathHelper.DegToRad,
            CoordinateSystem.Object, CoordinateSystem.World);

        Vector3 v;
        v = transOW * new Vector3(uv[0].X, uv[0].Y, 0.0);
        v = transformation * v;
        v = transWO * v;
        Vector2 newUvector = new(v.X, v.Y);

        v = transOW * new Vector3(uv[1].X, uv[1].Y, 0.0);
        v = transformation * v;
        v = transWO * v;
        Vector2 newVvector = new(v.X, v.Y);

        double newRotation = Vector2.Angle(newUvector) * MathHelper.RadToDeg;
        double newObliqueAngle = Vector2.Angle(newVvector) * MathHelper.RadToDeg;

        if (mirrText)
        {
            if (Vector2.CrossProduct(newUvector, newVvector) < 0)
            {
                newObliqueAngle = 90 - (newRotation - newObliqueAngle);
                if (!(Alignment is TextAlignment.Fit or TextAlignment.Aligned))
                {
                    newRotation += 180;
                }

                IsBackward = !IsBackward;
            }
            else
            {
                newObliqueAngle = 90 + (newRotation - newObliqueAngle);
            }
        }
        else
        {
            if (Vector2.CrossProduct(newUvector, newVvector) < 0.0)
            {
                newObliqueAngle = 90 - (newRotation - newObliqueAngle);

                if (Vector2.DotProduct(newUvector, uv[0]) < 0.0)
                {
                    newRotation += 180;

                    Alignment = Alignment switch
                    {
                        TextAlignment.TopLeft => TextAlignment.TopRight,
                        TextAlignment.TopRight => TextAlignment.TopLeft,
                        TextAlignment.MiddleLeft => TextAlignment.MiddleRight,
                        TextAlignment.MiddleRight => TextAlignment.MiddleLeft,
                        TextAlignment.BaselineLeft => TextAlignment.BaselineRight,
                        TextAlignment.BaselineRight => TextAlignment.BaselineLeft,
                        TextAlignment.BottomLeft => TextAlignment.BottomRight,
                        TextAlignment.BottomRight => TextAlignment.BottomLeft,
                        _ => Alignment
                    };
                }
                else
                {
                    Alignment = Alignment switch
                    {
                        TextAlignment.TopLeft => TextAlignment.BottomLeft,
                        TextAlignment.TopCenter => TextAlignment.BottomCenter,
                        TextAlignment.TopRight => TextAlignment.BottomRight,
                        TextAlignment.BottomLeft => TextAlignment.TopLeft,
                        TextAlignment.BottomCenter => TextAlignment.TopCenter,
                        TextAlignment.BottomRight => TextAlignment.TopRight,
                        _ => Alignment
                    };
                }
            }
            else
            {
                newObliqueAngle = 90 + (newRotation - newObliqueAngle);
            }
        }

        // the oblique angle is defined between -85 and 85 degrees
        newObliqueAngle = MathHelper.NormalizeAngle(newObliqueAngle);
        if (newObliqueAngle > 180)
        {
            newObliqueAngle = 180 - newObliqueAngle;
        }

        if (newObliqueAngle < -85)
        {
            newObliqueAngle = -85;
        }
        else if (newObliqueAngle > 85)
        {
            newObliqueAngle = 85;
        }

        // the height must be greater than zero, the cos is always positive between -85 and 85
        double newHeight = newVvector.Modulus() * Math.Cos(newObliqueAngle * MathHelper.DegToRad);
        newHeight = MathHelper.IsZero(newHeight) ? MathHelper.Epsilon : newHeight;

        // the width factor is defined between 0.01 and 100
        double newWidthFactor = newUvector.Modulus() / newHeight;
        if (newWidthFactor < 0.01)
        {
            newWidthFactor = 0.01;
        }
        else if (newWidthFactor > 100)
        {
            newWidthFactor = 100;
        }

        Position = newPosition;
        Normal = newNormal;
        Rotation = newRotation;
        Height = newHeight;
        WidthFactor = newWidthFactor;
        ObliqueAngle = newObliqueAngle;
    }

    /// <summary>
    /// Moves, scales, and/or rotates the current entity given a 4x4 transformation matrix.
    /// </summary>
    /// <param name="transformation">Transformation matrix.</param>
    /// <remarks>Matrix4 adopts the convention of using column vectors to represent a transformation matrix.</remarks>
    public void TransformBy(Matrix4 transformation)
    {
        Matrix3 m = new(transformation.M11, transformation.M12, transformation.M13,
            transformation.M21, transformation.M22, transformation.M23,
            transformation.M31, transformation.M32, transformation.M33);
        Vector3 v = new(transformation.M14, transformation.M24, transformation.M34);

        TransformBy(m, v);
    }

    /// <summary>
    /// Creates a new AttributeDefinition that is a copy of the current instance.
    /// </summary>
    /// <returns>A new AttributeDefinition that is a copy of this instance.</returns>
    public object Clone()
    {
        AttributeDefinition entity = new(Tag)
        {
            //Attribute definition properties
            Layer = (Layer)Layer.Clone(),
            Linetype = (Linetype)Linetype.Clone(),
            Color = (AciColor)Color.Clone(),
            Lineweight = Lineweight,
            Transparency = (Transparency)Transparency.Clone(),
            LinetypeScale = LinetypeScale,
            Normal = Normal,
            IsVisible = IsVisible,
            Prompt = Prompt,
            Value = attValue,
            Height = height,
            Width = width,
            WidthFactor = widthFactor,
            ObliqueAngle = obliqueAngle,
            Style = (TextStyle)style.Clone(),
            Position = Position,
            Flags = Flags,
            Rotation = rotation,
            Alignment = Alignment,
            IsBackward = IsBackward,
            IsUpsideDown = IsUpsideDown
        };

        foreach (XData data in XData.Values)
        {
            entity.XData.Add((XData)data.Clone());
        }

        return entity;
    }
}
